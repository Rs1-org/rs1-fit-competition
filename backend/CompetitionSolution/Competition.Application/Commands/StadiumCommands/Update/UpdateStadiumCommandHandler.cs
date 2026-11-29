using AutoMapper;
using Competition.Application.DTOs.StadiumDto;
using Competition.Application.Helpers;
using Competition.Application.Interfaces;
using Competition.Application.Services;
using Competition.Domain.Entities;
using Competition.Domain.Entities.MatchEntities;
using MediatR;

namespace Competition.Application.Commands.StadiumCommands.Update;

public class UpdateStadiumCommandHandler : IRequestHandler<UpdateStadiumCommand, StadiumDetailsDto>
{
    private readonly IMapper _mapper;
    private readonly IStadium _stadium;
    private readonly IGeoData _geoData;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IImageService _imageService;

    private readonly IPublicIdLookup _lookup;

    public UpdateStadiumCommandHandler(IMapper mapper, IStadium stadium, IGeoData geoData, IUnitOfWork unitOfWork, IImageService imageService, IPublicIdLookup lookup)
    {
        _lookup = lookup;
        _mapper = mapper;
        _stadium = stadium;
        _geoData = geoData;
        _unitOfWork = unitOfWork;
        _imageService = imageService;
    }

    public async Task<StadiumDetailsDto> Handle(UpdateStadiumCommand request, CancellationToken cancellationToken)
    {
        var stadium = await _stadium.GetBySlugAsync(request.Slug!, cancellationToken);
        if (stadium == null)
        {
            throw new KeyNotFoundException($"Couldn't find any stadium with slug {request.Slug}");
        }

        var slug = SlugHelper.GenerateSlug(request.Name!);
        if (await _stadium.SlugExistsAsync(slug, stadium.Id, cancellationToken))
            throw BusinessRule.Violation(nameof(request.Name), $"A stadium named '{request.Name}' (or a very similar name) already exists.");

        stadium.Name = request.Name;
        stadium.Capacity = request.Capacity;
        stadium.DateOfConstruction = DateTime.SpecifyKind(request.DateOfConstruction, DateTimeKind.Utc);
        // Set only the FK: nulling the loaded City navigation makes EF treat it as severing the required relationship.
        stadium.CityId = await _lookup.GetRequiredIdAsync<City>(request.CityPublicId, cancellationToken);
        stadium.Slug = slug;

        if (stadium.GeoData != null)
        {
            stadium.GeoData.Latitude = request.Latitude;
            stadium.GeoData.Longitude = request.Longitude;
            stadium.GeoData.Description = request.GeoDescription;
        }

        string? replacedPictureUrl = null;
        string? uploadedPictureUrl = null;
        if (request.Picture != null)
        {
            replacedPictureUrl = stadium.PictureUrl;
            uploadedPictureUrl = await _imageService.UploadImageAsync(request.Picture, cancellationToken);
            stadium.PictureUrl = uploadedPictureUrl;
        }

        try
        {
            await _stadium.UpdateAsync(stadium, cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
        catch
        {
            // The new picture was never saved to the stadium, so remove it before reporting the failure.
            await _imageService.TryDeleteImageAsync(uploadedPictureUrl);
            throw;
        }

        // Remove the old picture only once the new one is saved, so a failed update never loses the current image.
        await _imageService.TryDeleteImageAsync(replacedPictureUrl);

        // Reload so the response carries the new city's name and PublicId.
        var updated = await _stadium.GetBySlugAsync(stadium.Slug!, cancellationToken);

        return _mapper.Map<StadiumDetailsDto>(updated);
    }
}
