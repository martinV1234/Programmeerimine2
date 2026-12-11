using System;
using System.Linq;
using FluentValidation;
using KooliProjekt.Application.Data.Repositories;
using KooliProjekt.Application.Infrastructure.Files;
namespace KooliProjekt.Application.Features.Cars { public class ListFilesQueryValidator : AbstractValidator<ListFilesQuery> { public ListFilesQueryValidator(IUnitOfWork unitOfWork) { RuleFor(x => x.CarId).Cascade(CascadeMode.Stop).GreaterThan(0).MustAsync((id, ct) => unitOfWork.Cars.AnyAsync(e => e.Id == id, ct)).WithMessage("Related record does not exist."); } } }
