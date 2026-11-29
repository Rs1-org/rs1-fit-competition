using AutoMapper;
using Competition.Application.DTOs.CityDto;
using Competition.Application.Helpers;
using Competition.Application.Interfaces;
using Competition.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Competition.Application.Commands.CityCommands.Update
{
    public class UpdateCityCommandHandler : IRequestHandler<UpdateCityCommands,CityNameDto>
    {
        private readonly IMapper _mapper;
        private readonly ICity _city;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPublicIdLookup _lookup;

        public UpdateCityCommandHandler(IMapper mapper, ICity city, IUnitOfWork unitOfWork, IPublicIdLookup lookup)
        {
            _mapper = mapper;
            _city = city;
            _unitOfWork = unitOfWork;
            _lookup = lookup;
        }

        public async Task<CityNameDto>Handle(UpdateCityCommands request, CancellationToken cancellationToken)
        {
            var city = await _city.GetBySlugAsync(request.Slug, cancellationToken);
            if (city == null)
            {
                throw new KeyNotFoundException($"Couldn't find any city with {request.Slug}");
            }

            var slug = SlugHelper.GenerateSlug(request.Name);
            if (await _city.SlugExistsAsync(slug, city.Id, cancellationToken))
                throw BusinessRule.Violation(nameof(request.Name), $"A city named '{request.Name}' (or a very similar name) already exists.");

            city.Name = request.Name;
            city.Slug = slug;
            city.Population = request.Population;
            city.IsCapital = request.IsCapital;
            // Set only the FK: nulling the loaded Country navigation makes EF treat it as severing the required relationship.
            city.CountryId = await _lookup.GetRequiredIdAsync<Country>(request.CountryPublicId, cancellationToken);

            if (city.GeoData != null)
            {
                city.GeoData.Latitude = request.Latitude;
                city.GeoData.Longitude = request.Longitude;
                city.GeoData.Description = request.Description;
            }

            await _city.UpdateAsync(city, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            return _mapper.Map<CityNameDto>(city);
        }
    }
}
