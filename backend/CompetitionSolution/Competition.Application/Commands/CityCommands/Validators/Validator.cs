using Competition.Application.Commands.CityCommands.Create;
using Competition.Application.Commands.CityCommands.Delete;
using Competition.Application.Commands.CityCommands.Update;
using Competition.Application.Common.Validation;
using Competition.Application.Interfaces;
using Competition.Domain.Entities;
using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Competition.Application.Commands.CityCommands.Validators
{

    public class CreateCityCommandValidator : AbstractValidator<CreateCityCommand>
    {
        public CreateCityCommandValidator()
        {
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Population).GreaterThan(0);
            RuleFor(x => x.CountryPublicId).MustBeValidPublicId();
            RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
            RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        }
    }

    public class UpdateCityCommandValidator : AbstractValidator<UpdateCityCommands>
    {
        public UpdateCityCommandValidator(IPublicIdLookup lookup)
        {
            RuleFor(x => x.Slug).NotEmpty();
            RuleFor(x => x.Name).NotEmpty().MaximumLength(100);
            RuleFor(x => x.Population).GreaterThan(0);
            RuleFor(x => x.CountryPublicId)
                .NotEmpty()
                .MustReferenceExisting<UpdateCityCommands, Country>(lookup);
            RuleFor(x => x.Latitude).InclusiveBetween(-90, 90);
            RuleFor(x => x.Longitude).InclusiveBetween(-180, 180);
        }
    }

    public class DeleteCityCommandValidator : AbstractValidator<DeleteCityCommands>
    {
        public DeleteCityCommandValidator()
        {
            RuleFor(x => x.PublicId).MustBeValidPublicId();
        }
    }
}
