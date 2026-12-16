using KooliProjekt.Application.Features.Bookings;
using KooliProjekt.Application.Features.CarManufacturers;
using KooliProjekt.Application.Features.CarModels;
using KooliProjekt.Application.Features.Cars;
using KooliProjekt.Application.Features.InvoiceLines;
using KooliProjekt.Application.Features.Invoices;
using KooliProjekt.Application.Features.Public;
using KooliProjekt.Application.Features.Users;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;

internal sealed class TestUserProvider : IUserProvider
{
    public int Id { get; set; }

    public int? UserId() => Id;
}

internal static class FilterChecks
{
    public static async Task Run(IMediator mediator, DateTime date, Action<bool, string> check)
    {
        var earlier = date.AddDays(-1);
        var later = date.AddDays(1);
        var from = DateTime.UtcNow.AddYears(1);
        var until = from.AddDays(1);

        async Task Page<T>(
            IRequest<OperationResult<PagedResult<T>>> query,
            int expected,
            string label
        )
        {
            var response = await mediator.Send(query);
            check(
                !response.HasErrors
                    && response.Value.RowCount == expected
                    && response.Value.Results.Count == expected,
                label
            );
        }
        async Task List<T>(IRequest<OperationResult<List<T>>> query, int expected, string label)
        {
            var response = await mediator.Send(query);
            check(!response.HasErrors && response.Value.Count == expected, label);
        }

        await Page(
            new ListCarManufacturersQuery { Name = " xist ", HasModels = true },
            1,
            "ListCarManufacturers match"
        );
        await Page(
            new ListCarManufacturersQuery { Name = "missing" },
            0,
            "ListCarManufacturers Name"
        );
        await Page(
            new ListCarManufacturersQuery { HasModels = false },
            0,
            "ListCarManufacturers HasModels"
        );

        await Page(
            new ListCarModelsQuery { MinHourlyRate = 2, MaxHourlyRate = 2 },
            1,
            "ListCarModels match"
        );
        await Page(new ListCarModelsQuery { Name = "missing" }, 0, "ListCarModels Name");
        await Page(
            new ListCarModelsQuery { ManufacturerId = 999 },
            0,
            "ListCarModels ManufacturerId"
        );
        await Page(new ListCarModelsQuery { MinHourlyRate = 3 }, 0, "ListCarModels MinHourlyRate");
        await Page(new ListCarModelsQuery { MaxHourlyRate = 1 }, 0, "ListCarModels MaxHourlyRate");
        await Page(new ListCarModelsQuery { HasCars = false }, 0, "ListCarModels HasCars");
        await Page(
            new ListCarModelsQuery { MinHourlyRate = 3, MaxHourlyRate = 2 },
            0,
            "ListCarModels MinHourlyRate reversed"
        );

        await Page(
            new ListCarsQuery { RegistrationNo = " EXIST ", HasBookings = true },
            1,
            "ListCars match"
        );
        await Page(new ListCarsQuery { ModelId = 999 }, 0, "ListCars ModelId");
        await Page(new ListCarsQuery { RegistrationNo = "missing" }, 0, "ListCars RegistrationNo");
        await Page(new ListCarsQuery { HasBookings = false }, 0, "ListCars HasBookings");

        await Page(
            new ListBookingsQuery
            {
                StartedFrom = date,
                StartedTo = date,
                IsActive = false,
            },
            1,
            "ListBookings match"
        );
        await Page(new ListBookingsQuery { CarId = 999 }, 0, "ListBookings CarId");
        await Page(new ListBookingsQuery { StartedFrom = later }, 0, "ListBookings StartedFrom");
        await Page(new ListBookingsQuery { StartedTo = earlier }, 0, "ListBookings StartedTo");
        await Page(new ListBookingsQuery { IsActive = true }, 0, "ListBookings IsActive");
        await Page(new ListBookingsQuery { UserId = 999 }, 0, "ListBookings UserId");
        await Page(
            new ListBookingsQuery { StartedFrom = later, StartedTo = earlier },
            0,
            "ListBookings StartedFrom reversed"
        );

        await Page(new ListUsersQuery { IsAdmin = false }, 1, "ListUsers match");
        await Page(new ListUsersQuery { Name = "missing" }, 0, "ListUsers Name");
        await Page(new ListUsersQuery { Email = "missing" }, 0, "ListUsers Email");
        await Page(new ListUsersQuery { IsAdmin = true }, 0, "ListUsers IsAdmin");

        await Page(
            new ListInvoicesQuery
            {
                InvoiceFrom = date,
                InvoiceTo = date,
                HasLines = true,
            },
            1,
            "ListInvoices match"
        );
        await Page(new ListInvoicesQuery { InvoiceFrom = later }, 0, "ListInvoices InvoiceFrom");
        await Page(new ListInvoicesQuery { InvoiceTo = earlier }, 0, "ListInvoices InvoiceTo");
        await Page(new ListInvoicesQuery { IsPaid = true }, 0, "ListInvoices IsPaid");
        await Page(new ListInvoicesQuery { HasLines = false }, 0, "ListInvoices HasLines");
        await Page(new ListInvoicesQuery { UserId = 999 }, 0, "ListInvoices UserId");

        await Page(
            new ListInvoiceLinesQuery { MinTotal = 1, MaxTotal = 1 },
            1,
            "ListInvoiceLines match"
        );
        await Page(new ListInvoiceLinesQuery { BookingId = 999 }, 0, "ListInvoiceLines BookingId");
        await Page(
            new ListInvoiceLinesQuery { LineItem = "missing" },
            0,
            "ListInvoiceLines LineItem"
        );
        await Page(new ListInvoiceLinesQuery { Unit = "km" }, 0, "ListInvoiceLines Unit");
        await Page(new ListInvoiceLinesQuery { MinTotal = 2 }, 0, "ListInvoiceLines MinTotal");
        await Page(new ListInvoiceLinesQuery { MaxTotal = 0 }, 0, "ListInvoiceLines MaxTotal");

        await List(
            new AvailableCarsQuery(from, until) { MinHourlyRate = 2, MaxHourlyRate = 2 },
            1,
            "AvailableCars match"
        );
        await List(
            new AvailableCarsQuery(from, until) { ModelId = 999 },
            0,
            "AvailableCars ModelId"
        );
        await List(
            new AvailableCarsQuery(from, until) { RegistrationNo = "missing" },
            0,
            "AvailableCars RegistrationNo"
        );
        await List(
            new AvailableCarsQuery(from, until) { MinHourlyRate = 3 },
            0,
            "AvailableCars MinHourlyRate"
        );
        await List(
            new AvailableCarsQuery(from, until) { MaxHourlyRate = 1 },
            0,
            "AvailableCars MaxHourlyRate"
        );

        await List(new MyRentalsQuery { IsActive = false }, 1, "MyRentals match");
        await List(new MyRentalsQuery { CarId = 999 }, 0, "MyRentals CarId");
        await List(new MyRentalsQuery { StartedFrom = later }, 0, "MyRentals StartedFrom");
        await List(new MyRentalsQuery { StartedTo = earlier }, 0, "MyRentals StartedTo");
        await List(new MyRentalsQuery { IsActive = true }, 0, "MyRentals IsActive");

        await Page(new PagedMyRentalsQuery { IsActive = false }, 1, "PagedMyRentals match");
        await Page(new PagedMyRentalsQuery { CarId = 999 }, 0, "PagedMyRentals CarId");
        await Page(
            new PagedMyRentalsQuery { StartedFrom = later },
            0,
            "PagedMyRentals StartedFrom"
        );
        await Page(new PagedMyRentalsQuery { StartedTo = earlier }, 0, "PagedMyRentals StartedTo");
        await Page(new PagedMyRentalsQuery { IsActive = true }, 0, "PagedMyRentals IsActive");

        await List(new MyInvoicesQuery { HasLines = true, IsPaid = false }, 1, "MyInvoices match");
        await List(new MyInvoicesQuery { InvoiceFrom = later }, 0, "MyInvoices InvoiceFrom");
        await List(new MyInvoicesQuery { InvoiceTo = earlier }, 0, "MyInvoices InvoiceTo");
        await List(new MyInvoicesQuery { IsPaid = true }, 0, "MyInvoices IsPaid");
        await List(new MyInvoicesQuery { HasLines = false }, 0, "MyInvoices HasLines");
    }
}
