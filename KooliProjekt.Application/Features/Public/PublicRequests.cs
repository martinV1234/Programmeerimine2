using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentValidation;
using KooliProjekt.Application.Authentication;
using KooliProjekt.Application.Behaviors;
using KooliProjekt.Application.Data;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure;
using KooliProjekt.Application.Infrastructure.Paging;
using KooliProjekt.Application.Infrastructure.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Features.Public;
public record ProfileDto(int Id,string Name,string Phone,string Email);
public record CarInfo(int Id,string RegistrationNo,string Manufacturer,string Model,decimal KmRate,decimal HourlyRate);
public record RentalInfo(int Id,int CarId,string RegistrationNo,DateTime Started,DateTime Finished,bool IsActive,decimal StartKm,decimal FinishKm,decimal KmRate,decimal HourlyRate);
public record InvoiceLineInfo(int Id,string LineItem,decimal Price,string Unit,decimal Quantity,decimal Total);
public record InvoiceInfo(int Id,DateTime InvoiceDate,DateTime DueDate,bool IsPaid,List<InvoiceLineInfo> Lines);
public record MyProfileQuery : IRequest<OperationResult<ProfileDto>>;
public record UpdateMyProfileCommand(string Name,string Phone,string Email) : IRequest<OperationResult>;
public record AvailableCarsQuery(DateTime From, DateTime Until) : IRequest<OperationResult<List<CarInfo>>>
{
    public string RegistrationNo { get; set; }
    public int? ModelId { get; set; }
    public decimal? MinHourlyRate { get; set; }
    public decimal? MaxHourlyRate { get; set; }
}

public abstract class RentalFilters
{
    public int? CarId { get; set; }
    public DateTime? StartedFrom { get; set; }
    public DateTime? StartedTo { get; set; }
    public bool? IsActive { get; set; }
}

public sealed class MyRentalsQuery : RentalFilters, IRequest<OperationResult<List<RentalInfo>>> { }

public sealed class PagedMyRentalsQuery : RentalFilters, IRequest<OperationResult<PagedResult<RentalInfo>>>
{
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 10;
}
public record MyRentalQuery(int Id) : IRequest<OperationResult<RentalInfo>>;
public record RentCarCommand(int CarId, DateTime Until, decimal StartKm) : IRequest<OperationResult<int>>, ITransactional
{
    IsolationLevel ITransactional.IsolationLevel => IsolationLevel.Serializable;
}

public record FinishMyRentalCommand(int Id, decimal FinishKm) : IRequest<OperationResult>, ITransactional
{
    IsolationLevel ITransactional.IsolationLevel => IsolationLevel.Serializable;
}

public record CancelMyBookingCommand(int Id) : IRequest<OperationResult>, ITransactional
{
    IsolationLevel ITransactional.IsolationLevel => IsolationLevel.Serializable;
}

public sealed class MyInvoicesQuery : IRequest<OperationResult<List<InvoiceInfo>>>
{
    public DateTime? InvoiceFrom { get; set; }
    public DateTime? InvoiceTo { get; set; }
    public bool? IsPaid { get; set; }
    public bool? HasLines { get; set; }
}
public record MyInvoiceQuery(int Id) : IRequest<OperationResult<InvoiceInfo>>;
public record RegisterCommand(string Name,string Phone,string Email,string Password) : IRequest<OperationResult>;
public class UpdateMyProfileValidator : AbstractValidator<UpdateMyProfileCommand> {
 public UpdateMyProfileValidator() { RuleFor(x=>x.Name).NotEmpty().Length(2,25); RuleFor(x=>x.Phone).NotEmpty().Length(5,20); RuleFor(x=>x.Email).NotEmpty().EmailAddress().MaximumLength(254); }
}
public class RegisterValidator : AbstractValidator<RegisterCommand> {
 public RegisterValidator() { RuleFor(x=>x.Name).NotEmpty().Length(2,25); RuleFor(x=>x.Phone).NotEmpty().Length(5,20); RuleFor(x=>x.Email).NotEmpty().EmailAddress().MaximumLength(254); RuleFor(x=>x.Password).NotEmpty().MinimumLength(8).MaximumLength(255); }
}
public class PublicHandler : IRequestHandler<MyProfileQuery,OperationResult<ProfileDto>>, IRequestHandler<UpdateMyProfileCommand,OperationResult>, IRequestHandler<AvailableCarsQuery,OperationResult<List<CarInfo>>>, IRequestHandler<MyRentalsQuery,OperationResult<List<RentalInfo>>>, IRequestHandler<PagedMyRentalsQuery, OperationResult<PagedResult<RentalInfo>>>, IRequestHandler<MyRentalQuery,OperationResult<RentalInfo>>, IRequestHandler<CancelMyBookingCommand, OperationResult>, IRequestHandler<RentCarCommand,OperationResult<int>>, IRequestHandler<FinishMyRentalCommand,OperationResult>, IRequestHandler<MyInvoicesQuery,OperationResult<List<InvoiceInfo>>>, IRequestHandler<MyInvoiceQuery,OperationResult<InvoiceInfo>>, IRequestHandler<RegisterCommand,OperationResult> {
 readonly ApplicationDbContext db;
 readonly IUserProvider user;
 readonly IUnitOfWork unitOfWork;

 public PublicHandler(ApplicationDbContext db, IUserProvider user, IUnitOfWork unitOfWork)
 {
  this.db = db;
  this.user = user;
  this.unitOfWork = unitOfWork;
 }

 int UserId => user.UserId() ?? 0;
 IQueryable<RentalInfo> Rentals(int? id = null, RentalFilters filter = null)
 {
  var query = db.Bookings.AsNoTracking().Where(b => b.UserId == UserId && (!id.HasValue || b.Id == id));
  if (filter != null)
  {
   if (filter.CarId is { } carId)
    query = query.Where(b => b.CarId == carId);
   if (filter.StartedFrom is { } startedFrom)
    query = query.Where(b => b.Started >= startedFrom);
   if (filter.StartedTo is { } startedTo)
    query = query.Where(b => b.Started <= startedTo);
   if (filter.IsActive is { } isActive)
    query = query.Where(b => b.IsActive == isActive);
  }
  return query.OrderByDescending(b => b.Started).ThenByDescending(b => b.Id)
   .Select(b => new RentalInfo(b.Id, b.CarId, b.Car.RegistrationNo, b.Started, b.Finished, b.IsActive, b.StartKm, b.FinishKm, b.KmRate, b.HourlyRate));
 }

 IQueryable<InvoiceInfo> Invoices(int? id = null, MyInvoicesQuery filter = null)
 {
  var userId = UserId;
  var query = db.Invoices.AsNoTracking().Where(i => i.UserId == userId && (!id.HasValue || i.Id == id));
  if (filter != null)
  {
   if (filter.InvoiceFrom is { } invoiceFrom)
    query = query.Where(i => i.InvoiceDate >= invoiceFrom);
   if (filter.InvoiceTo is { } invoiceTo)
    query = query.Where(i => i.InvoiceDate <= invoiceTo);
   if (filter.IsPaid is { } isPaid)
    query = query.Where(i => i.IsPaid == isPaid);
   if (filter.HasLines is { } hasLines)
    query = query.Where(i => i.InvoiceLines.Any(l => l.Booking.UserId == userId) == hasLines);
  }
  return query.OrderByDescending(i => i.InvoiceDate)
   .Select(i => new InvoiceInfo(i.Id, i.InvoiceDate, i.DueDate, i.IsPaid, i.InvoiceLines.Where(l => l.Booking.UserId == userId)
    .Select(l => new InvoiceLineInfo(l.Id, l.LineItem, l.Price, l.Unit, l.Quantity, l.Total)).ToList()));
 }
 public async Task<OperationResult<ProfileDto>> Handle(MyProfileQuery q,CancellationToken ct) => new(await db.Users.AsNoTracking().Where(u=>u.Id==UserId).Select(u=>new ProfileDto(u.Id,u.Name,u.Phone,u.Email)).FirstOrDefaultAsync(ct));
 public async Task<OperationResult> Handle(UpdateMyProfileCommand q,CancellationToken ct) {
  var r=new OperationResult(); var u=await db.Users.FirstOrDefaultAsync(x=>x.Id==UserId,ct); if(u==null)return r.AddError("Kasutajat ei leitud.");
  var email=q.Email.Trim(); if(await db.Users.AnyAsync(x=>x.Id!=UserId && x.Email==email,ct))return r.AddError("E-posti aadress on juba kasutusel.");
  u.Name=q.Name.Trim();u.Phone=q.Phone.Trim();u.Email=email;await db.SaveChangesAsync(ct);return r;
 }
 public async Task<OperationResult> Handle(RegisterCommand q,CancellationToken ct) {
  var r=new OperationResult();var email=q.Email.Trim();if(await db.Users.AnyAsync(x=>x.Email==email,ct))return r.AddError("E-posti aadress on juba kasutusel.");
  db.Users.Add(new User{Name=q.Name.Trim(),Phone=q.Phone.Trim(),Email=email,Password=PasswordHelper.Hash(q.Password),IsAdmin=false});await db.SaveChangesAsync(ct);return r;
 }
 public async Task<OperationResult<List<CarInfo>>> Handle(AvailableCarsQuery q,CancellationToken ct) {
  if(q.From==default || q.Until<=q.From || q.From<DateTime.UtcNow.AddMinutes(-1))return new OperationResult<List<CarInfo>>().AddError("Vali kehtiv tulevane rendiperiood (UTC).");
  if (q.ModelId <= 0 || q.MinHourlyRate > q.MaxHourlyRate)
   return new(new List<CarInfo>());

  var query = db.Cars.AsNoTracking().Where(c => !c.Bookings.Any(b => b.IsActive || (b.Started < q.Until && b.Finished > q.From)));
  var registrationNo = q.RegistrationNo?.Trim();
  if (!string.IsNullOrEmpty(registrationNo))
   query = query.Where(c => c.RegistrationNo.Contains(registrationNo));
  if (q.ModelId is { } modelId)
   query = query.Where(c => c.CarModelId == modelId);
  if (q.MinHourlyRate is { } minHourlyRate)
   query = query.Where(c => c.CarModel.HourlyRate >= minHourlyRate);
  if (q.MaxHourlyRate is { } maxHourlyRate)
   query = query.Where(c => c.CarModel.HourlyRate <= maxHourlyRate);

  var cars = await query.OrderBy(c => c.Id)
   .Select(c => new CarInfo(c.Id, c.RegistrationNo, c.CarModel.CarManufacturer.Name, c.CarModel.Name, c.CarModel.KmRate, c.CarModel.HourlyRate))
   .ToListAsync(ct);
  return new(cars);
 }
 public async Task<OperationResult<List<RentalInfo>>> Handle(MyRentalsQuery query, CancellationToken ct)
  => new(await Rentals(filter: query).ToListAsync(ct));

 public async Task<OperationResult<PagedResult<RentalInfo>>> Handle(PagedMyRentalsQuery query, CancellationToken ct)
 {
  if (query.CarId <= 0 || query.StartedFrom > query.StartedTo)
   return new(PagedResult<RentalInfo>.Empty(query.PageSize, query.Page));

  return new(await Rentals(filter: query).GetPagedAsync(query.Page, query.PageSize, ct));
 }

 public async Task<OperationResult> Handle(CancelMyBookingCommand command, CancellationToken ct)
 {
  var result = new OperationResult();
  var cancelled = await unitOfWork.BookingRepository.CancelUpcomingAsync(command.Id, UserId, DateTime.UtcNow, ct);
  if (cancelled == 0)
  {
   result.AddError("Tühistatavat broneeringut ei leitud.");
  }
  return result;
 }

 public async Task<OperationResult<RentalInfo>> Handle(MyRentalQuery q,CancellationToken ct)=>new(await Rentals(q.Id).FirstOrDefaultAsync(ct));
 public async Task<OperationResult<List<InvoiceInfo>>> Handle(MyInvoicesQuery query, CancellationToken ct)
  => new(await Invoices(filter: query).ToListAsync(ct));
 public async Task<OperationResult<InvoiceInfo>> Handle(MyInvoiceQuery q,CancellationToken ct)=>new(await Invoices(q.Id).FirstOrDefaultAsync(ct));
 public async Task<OperationResult<int>> Handle(RentCarCommand q,CancellationToken ct) {
  var r=new OperationResult<int>();var now=DateTime.UtcNow;
  if(q.Until<=now || q.StartKm<0 || q.StartKm>99999999.99m || decimal.Round(q.StartKm,2)!=q.StartKm)return r.AddError("Kontrolli lõppaega ja algset läbisõitu.");
  if(!await db.Users.AnyAsync(u=>u.Id==UserId,ct))return r.AddError("Kasutajat ei leitud.");
  var car=await db.Cars.Include(c=>c.CarModel).FirstOrDefaultAsync(c=>c.Id==q.CarId,ct);if(car==null)return r.AddError("Autot ei leitud.");
  if(await db.Bookings.AnyAsync(b=>(b.IsActive || (b.Started<q.Until && b.Finished>now)) && (b.CarId==q.CarId || b.UserId==UserId),ct))return r.AddError("Auto või kasutaja on sel ajal juba rendiga seotud.");
  var b=new Booking{CarId=car.Id,UserId=UserId,Started=now,Finished=q.Until,IsActive=true,StartKm=q.StartKm,FinishKm=q.StartKm,KmRate=car.CarModel.KmRate,HourlyRate=car.CarModel.HourlyRate};
  await unitOfWork.BookingRepository.AddAsync(b, ct);
  r.Value = b.Id;
  return r;
 }
 public async Task<OperationResult> Handle(FinishMyRentalCommand q,CancellationToken ct) {
  var r=new OperationResult();
  var b=await db.Bookings.FirstOrDefaultAsync(x=>x.Id==q.Id && x.UserId==UserId,ct);
  if(b==null)return r.AddError("Renti ei leitud.");
  var now=DateTime.UtcNow;
  if(!b.IsActive || b.Started>now)return r.AddError("See rent ei ole käimas.");
  var distance=q.FinishKm-b.StartKm;
  if(distance<0 || q.FinishKm>99999999.99m || decimal.Round(q.FinishKm,2)!=q.FinishKm || distance>100000m)
   return r.AddError("Kontrolli lõppläbisõitu; see peab olema algsest suurem või võrdne ning läbitud vahemaa kuni 100 000 km.");
  // Bill each started hundredth of an hour; both quantities use two decimal places.
  var hours=Math.Max(0.01m,Math.Ceiling((decimal)(now-b.Started).TotalHours*100m)/100m);
  var timeTotal=Math.Round(hours*b.HourlyRate,2,MidpointRounding.AwayFromZero);
  var distanceTotal=Math.Round(distance*b.KmRate,2,MidpointRounding.AwayFromZero);
  if(hours>100000m || timeTotal>1000000m || distanceTotal>1000000m)
   return r.AddError("Rendi arvestus ületab lubatud piiri. Pöördu administraatori poole.");
  b.Finished=now;b.FinishKm=q.FinishKm;b.IsActive=false;
  var invoice=new Invoice { UserId=UserId,InvoiceDate=now,DueDate=now.AddDays(14),IsPaid=false };
  invoice.InvoiceLines.Add(new InvoiceLine { BookingId=b.Id,LineItem="Autorendi aeg",Unit="h",Price=b.HourlyRate,Quantity=hours,Total=timeTotal });
  if(distance>0)invoice.InvoiceLines.Add(new InvoiceLine { BookingId=b.Id,LineItem="Autorendi läbisõit",Unit="km",Price=b.KmRate,Quantity=distance,Total=distanceTotal });
  db.Invoices.Add(invoice);
  await db.SaveChangesAsync(ct);
  return r;
 }
}
