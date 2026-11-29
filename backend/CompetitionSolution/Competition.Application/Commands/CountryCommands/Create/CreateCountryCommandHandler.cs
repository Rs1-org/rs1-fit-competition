using AutoMapper;
using Competition.Application.DTOs.CountryDto;
using Competition.Application.Helpers;
using Competition.Application.Interfaces;
using Competition.Application.Services;
using Competition.Domain.Entities;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Competition.Application.Commands.CountryCommands.Create
{
    public class CreateCountryCommandHandler : IRequestHandler<CreateCountryCommands,CountryNameDto>
    {
        private readonly IMapper _mapper;
        private readonly ICountry _country;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        public CreateCountryCommandHandler(IMapper mapper, ICountry country, IUnitOfWork unitOfWork, IImageService imageService)
        {
            _mapper = mapper;
            _country = country;
            _unitOfWork = unitOfWork;
            _imageService = imageService;
        }

        public async Task<CountryNameDto>Handle(CreateCountryCommands request,CancellationToken cancellationToken)
        {
            var country = _mapper.Map<Country>(request);

            if (country == null)
            {
                throw new ValidationException("Couldn't create country");
            }

            // Same slug = same URL, so a second country with that name could never be opened.
            if (await _country.SlugExistsAsync(country.Slug!, null, cancellationToken))
                throw BusinessRule.Violation(nameof(request.Name), $"A country named '{request.Name}' (or a very similar name) already exists.");

            // The flag picture is optional; uploaded only once the country can be created.
            string? uploadedPictureUrl = null;
            if (request.Picture != null)
            {
                uploadedPictureUrl = await _imageService.UploadImageAsync(request.Picture, cancellationToken);
                country.PictureUrl = uploadedPictureUrl;
            }


            try
            {
                await _country.AddAsync(country, cancellationToken);
                await _unitOfWork.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // The country was not saved, so the uploaded flag would be an orphaned file.
                await _imageService.TryDeleteImageAsync(uploadedPictureUrl);
                throw;
            }

            return _mapper.Map<CountryNameDto>(country);
        }
    }
}
