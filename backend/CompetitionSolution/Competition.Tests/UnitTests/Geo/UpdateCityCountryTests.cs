using Competition.Application.Commands.CityCommands.Update;
using Competition.Application.Commands.CityCommands.Validators;
using Competition.Application.DTOs.CityDto;
using Competition.Application.Interfaces;
using Competition.Domain.Entities;
using Competition.Tests.Infrastructure;
using FluentAssertions;
using Moq;
using Xunit;
using CityEntity = Competition.Domain.Entities.City;

namespace Competition.Tests.UnitTests.Geo;

/// <summary>COMP-159: editing a city can move it to another country, and the country must exist.</summary>
public class UpdateCityCountryTests : BaseUnitTest
{
    private readonly Mock<ICity> _cities = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPublicIdLookup> _lookup = new();

    private static string PublicId() => Guid.NewGuid().ToString("N");

    private static UpdateCityCommands ValidCommand(string countryPublicId) => new()
    {
        Slug = "mostar",
        Name = "Mostar",
        Population = 100000,
        Latitude = 43.34m,
        Longitude = 17.81m,
        CountryPublicId = countryPublicId
    };

    [Fact]
    public async Task Handle_NewCountry_ShouldSetCountryIdAndSave()
    {
        var oldCountryId = Guid.NewGuid();
        var newCountryId = Guid.NewGuid();
        var newCountryPublicId = PublicId();
        var city = new CityEntity { Id = Guid.NewGuid(), Name = "Mostar", Slug = "mostar", CountryId = oldCountryId, GeoDataId = Guid.Empty };
        _cities.Setup(c => c.GetBySlugAsync("mostar", It.IsAny<CancellationToken>())).ReturnsAsync(city);
        _lookup.Setup(l => l.GetRequiredIdAsync<Country>(newCountryPublicId, It.IsAny<CancellationToken>())).ReturnsAsync(newCountryId);
        MapperMock.Setup(m => m.Map<CityNameDto>(It.IsAny<CityEntity>())).Returns(new CityNameDto { Name = "Mostar" });
        var handler = new UpdateCityCommandHandler(Mapper, _cities.Object, _unitOfWork.Object, _lookup.Object);

        await handler.Handle(ValidCommand(newCountryPublicId), CancellationToken.None);

        city.CountryId.Should().Be(newCountryId);
        _cities.Verify(c => c.UpdateAsync(city, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UnknownCountry_ShouldThrowAndNotSave()
    {
        var city = new CityEntity { Id = Guid.NewGuid(), Name = "Mostar", Slug = "mostar", CountryId = Guid.NewGuid(), GeoDataId = Guid.Empty };
        _cities.Setup(c => c.GetBySlugAsync("mostar", It.IsAny<CancellationToken>())).ReturnsAsync(city);
        _lookup.Setup(l => l.GetRequiredIdAsync<Country>(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new KeyNotFoundException());
        var handler = new UpdateCityCommandHandler(Mapper, _cities.Object, _unitOfWork.Object, _lookup.Object);

        var act = () => handler.Handle(ValidCommand(PublicId()), CancellationToken.None);

        await act.Should().ThrowAsync<KeyNotFoundException>();
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Validator_EmptyCountry_ShouldFail()
    {
        var result = await new UpdateCityCommandValidator(new AlwaysFoundLookup()).ValidateAsync(ValidCommand(""));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == nameof(UpdateCityCommands.CountryPublicId));
    }

    [Fact]
    public async Task Validator_UnknownCountry_ShouldFail()
    {
        _lookup.Setup(l => l.GetIdByPublicIdAsync<Country>(It.IsAny<string?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Guid?)null);

        var result = await new UpdateCityCommandValidator(_lookup.Object).ValidateAsync(ValidCommand(PublicId()));

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle(e => e.PropertyName == nameof(UpdateCityCommands.CountryPublicId));
    }

    [Fact]
    public async Task Validator_ExistingCountry_ShouldPass()
    {
        var result = await new UpdateCityCommandValidator(new AlwaysFoundLookup()).ValidateAsync(ValidCommand(PublicId()));

        result.IsValid.Should().BeTrue();
    }
}
