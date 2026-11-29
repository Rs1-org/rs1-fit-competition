using AutoMapper;
using Competition.Application.DTOs.StadiumDto;
using Competition.Application.Helpers;
using Competition.Application.Interfaces;
using Competition.Application.Services;
using Competition.Domain.Entities;
using Competition.Domain.Entities.MatchEntities;
using FluentValidation;
using MediatR;

namespace Competition.Application.Commands.StadiumCommands.Create;

public class CreateStadiumCommandHandler : IRequestHandler<CreateStadiumCommand, StadiumDetailsDto>
{
    private readonly IStadium _stadium;
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageService _imageService;

    private readonly IPublicIdLookup _lookup;

    public CreateStadiumCommandHandler(IStadium stadium, IMapper mapper, IUnitOfWork unitOfWork, IImageService imageService, IPublicIdLookup lookup)
    {
        _lookup = lookup;
        _stadium = stadium;
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _imageService = imageService;
    }

    public async Task<StadiumDetailsDto> Handle(CreateStadiumCommand request, CancellationToken cancellationToken)
    {
        // Unknown city → KeyNotFoundException (404) before the picture is uploaded.
        var cityId = await _lookup.GetRequiredIdAsync<City>(request.CityPublicId, cancellationToken);

        var geoData = _mapper.Map<GeoData>(request);

        var stadium = _mapper.Map<Stadium>(request);
        if (stadium == null)
        {
            throw new ValidationException("Couldn't create stadium");
        }

        // Same slug = same URL, so a second stadium with that name could never be opened.
        if (await _stadium.SlugExistsAsync(stadium.Slug!, null, cancellationToken))
            throw BusinessRule.Violation(nameof(request.Name), $"A stadium named '{request.Name}' (or a very similar name) already exists.");

        // Attached by navigation: GeoData and the stadium are inserted in the same SaveChanges.
        stadium.GeoData = geoData;
        stadium.CityId = cityId;
        stadium.DateOfConstruction = DateTime.SpecifyKind(stadium.DateOfConstruction, DateTimeKind.Utc);

        string? uploadedPictureUrl = null;
        if (request.Picture != null)
        {
            uploadedPictureUrl = await _imageService.UploadImageAsync(request.Picture, cancellationToken);
            stadium.PictureUrl = uploadedPictureUrl;
        }

        try
        {
            await _stadium.AddAsync(stadium, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // The stadium was not saved, so the uploaded picture would be an orphaned file.
            await _imageService.TryDeleteImageAsync(uploadedPictureUrl);
            throw;
        }

        var created = await _stadium.GetBySlugAsync(stadium.Slug!, cancellationToken);
        return _mapper.Map<StadiumDetailsDto>(created);
    }
}
