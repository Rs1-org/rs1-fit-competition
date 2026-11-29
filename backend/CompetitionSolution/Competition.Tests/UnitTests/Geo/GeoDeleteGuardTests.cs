using Competition.Application.Commands.CityCommands.Delete;
using Competition.Application.Commands.CountryCommands.Delete;
using Competition.Application.Commands.StadiumCommands.Delete;
using Competition.Application.Interfaces;
using Competition.Domain.Entities;
using Competition.Infrastructure.Data;
using Competition.Infrastructure.Repositories;
using Competition.Tests.Infrastructure;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Moq;
using NodaTime;
using Xunit;
using CityEntity = Competition.Domain.Entities.City;
using CountryEntity = Competition.Domain.Entities.Country;
using FluentValidationException = FluentValidation.ValidationException;
using StadiumEntity = Competition.Domain.Entities.MatchEntities.Stadium;

namespace Competition.Tests.UnitTests.Geo;

/// <summary>COMP-160: a country, city or stadium with live linked records cannot be deleted; without them it is still soft-deleted.</summary>
public class GeoDeleteGuardTests : BaseUnitTest
{
    private readonly Mock<ICountry> _countries = new();
    private readonly Mock<ICity> _cities = new();
    private readonly Mock<IStadium> _stadiums = new();
    private readonly Mock<IGeoData> _geoData = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IPublicIdLookup> _lookup = new();

    private T Found<T>(T entity) where T : BaseEntity
    {
        _lookup.Setup(l => l.GetRequiredEntityAsync<T>(entity.PublicId, It.IsAny<CancellationToken>())).ReturnsAsync(entity);
        return entity;
    }

    private static CountryEntity NewCountry() => new() { Id = Guid.NewGuid(), PublicId = BaseEntity.NewPublicId(), Name = "Croatia" };
    private static CityEntity NewCity() => new() { Id = Guid.NewGuid(), PublicId = BaseEntity.NewPublicId(), Name = "Mostar", CountryId = Guid.NewGuid(), GeoDataId = Guid.NewGuid() };
    private static StadiumEntity NewStadium() => new() { Id = Guid.NewGuid(), PublicId = BaseEntity.NewPublicId(), Name = "Grbavica", GeoDataId = Guid.NewGuid() };

    private static async Task ShouldBlock(Func<Task> act, string message) =>
        (await act.Should().ThrowAsync<FluentValidationException>())
            .Which.Errors.Should().ContainSingle(e => e.PropertyName == "PublicId" && e.ErrorMessage == message);

    private void NothingSaved() => _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);
    private void Saved() => _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);

    // ---------- Handlers ----------

    [Fact]
    public async Task DeleteCountry_WithCities_ShouldThrowAndNotDelete()
    {
        var country = Found(NewCountry());
        _countries.Setup(c => c.GetLinkedRecordAsync(country.Id, It.IsAny<CancellationToken>())).ReturnsAsync("cities");
        var handler = new DeleteCountryCommandsHandler(Mapper, _countries.Object, _unitOfWork.Object, _lookup.Object);

        await ShouldBlock(() => handler.Handle(new DeleteCountryCommands { PublicId = country.PublicId }, CancellationToken.None),
            "This country still has cities. Delete or move them first.");
        _countries.Verify(c => c.DeleteAsync(It.IsAny<CountryEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    [Fact]
    public async Task DeleteCountry_WithoutLinks_ShouldSoftDelete()
    {
        var country = Found(NewCountry());
        var handler = new DeleteCountryCommandsHandler(Mapper, _countries.Object, _unitOfWork.Object, _lookup.Object);

        await handler.Handle(new DeleteCountryCommands { PublicId = country.PublicId }, CancellationToken.None);

        _countries.Verify(c => c.DeleteAsync(country, It.IsAny<CancellationToken>()), Times.Once);
        Saved();
    }

    [Fact]
    public async Task DeleteCity_WithStadiums_ShouldThrowAndNotDelete()
    {
        var city = Found(NewCity());
        _cities.Setup(c => c.GetLinkedRecordAsync(city.Id, It.IsAny<CancellationToken>())).ReturnsAsync("stadiums");
        var handler = new DeleteCityCommandHandler(_cities.Object, Mapper, _unitOfWork.Object, _lookup.Object);

        await ShouldBlock(() => handler.Handle(new DeleteCityCommands { PublicId = city.PublicId }, CancellationToken.None),
            "This city still has stadiums. Delete or move them first.");
        _cities.Verify(c => c.DeleteAsync(It.IsAny<CityEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    [Fact]
    public async Task DeleteCity_WithoutLinks_ShouldSoftDelete()
    {
        var city = Found(NewCity());
        var handler = new DeleteCityCommandHandler(_cities.Object, Mapper, _unitOfWork.Object, _lookup.Object);

        await handler.Handle(new DeleteCityCommands { PublicId = city.PublicId }, CancellationToken.None);

        _cities.Verify(c => c.DeleteAsync(city, It.IsAny<CancellationToken>()), Times.Once);
        Saved();
    }

    [Fact]
    public async Task DeleteStadium_WithMatches_ShouldThrowAndNotDelete()
    {
        var stadium = Found(NewStadium());
        _stadiums.Setup(s => s.GetLinkedRecordAsync(stadium.Id, It.IsAny<CancellationToken>())).ReturnsAsync("matches");
        var handler = new DeleteStadiumCommandHandler(_stadiums.Object, _geoData.Object, _unitOfWork.Object, _lookup.Object);

        await ShouldBlock(() => handler.Handle(new DeleteStadiumCommand { PublicId = stadium.PublicId }, CancellationToken.None),
            "This stadium still has matches. Delete or move them first.");
        _stadiums.Verify(s => s.DeleteAsync(It.IsAny<StadiumEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        _geoData.Verify(g => g.DeleteAsync(It.IsAny<GeoData>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    [Fact]
    public async Task DeleteStadium_WithoutLinks_ShouldSoftDelete()
    {
        var stadium = Found(NewStadium());
        var handler = new DeleteStadiumCommandHandler(_stadiums.Object, _geoData.Object, _unitOfWork.Object, _lookup.Object);

        (await handler.Handle(new DeleteStadiumCommand { PublicId = stadium.PublicId }, CancellationToken.None)).Should().BeTrue();

        _stadiums.Verify(s => s.DeleteAsync(stadium, It.IsAny<CancellationToken>()), Times.Once);
        Saved();
    }

    // ---------- Repositories (EF in-memory, soft-delete filter applied) ----------

    private static AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase("Comp160_" + Guid.NewGuid()).Options);

    private static async Task<(AppDbContext Context, CountryEntity Country, CityEntity City, StadiumEntity Stadium)> SeedAsync()
    {
        var context = NewContext();
        var country = new CountryEntity { PublicId = BaseEntity.NewPublicId(), Name = "Bosnia and Herzegovina", Slug = "bih" };
        var city = new CityEntity
        {
            PublicId = BaseEntity.NewPublicId(), Name = "Sarajevo", Slug = "sarajevo", Country = country,
            GeoData = new GeoData { Latitude = 43.85m, Longitude = 18.41m }, CountryId = Guid.Empty, GeoDataId = Guid.Empty,
        };
        var stadium = new StadiumEntity
        {
            PublicId = BaseEntity.NewPublicId(), Name = "Grbavica", Slug = "grbavica", City = city,
            GeoData = new GeoData { Latitude = 43.85m, Longitude = 18.39m },
        };
        context.Stadiums.Add(stadium);
        await context.SaveChangesAsync();
        return (context, country, city, stadium);
    }

    [Fact]
    public async Task Repositories_ShouldReportLiveChildren()
    {
        var (context, country, city, stadium) = await SeedAsync();

        (await new CountryRepository(context).GetLinkedRecordAsync(country.Id)).Should().Be("cities");
        (await new CityRepository(context).GetLinkedRecordAsync(city.Id)).Should().Be("stadiums");
        (await new StadiumRepository(context).GetLinkedRecordAsync(stadium.Id)).Should().BeNull();

        context.Clubs.Add(new Club { PublicId = BaseEntity.NewPublicId(), Name = "FK Zeljeznicar", Slug = "fk-zeljeznicar", StadiumId = stadium.Id });
        await context.SaveChangesAsync();
        (await new StadiumRepository(context).GetLinkedRecordAsync(stadium.Id)).Should().Be("clubs");
    }

    [Fact]
    public async Task Repositories_ShouldIgnoreSoftDeletedChildren()
    {
        var (context, country, city, stadium) = await SeedAsync();
        var now = SystemClock.Instance.GetCurrentInstant();
        stadium.DeletedAt = now;
        city.DeletedAt = now;
        await context.SaveChangesAsync();

        (await new CityRepository(context).GetLinkedRecordAsync(city.Id)).Should().BeNull();
        (await new CountryRepository(context).GetLinkedRecordAsync(country.Id)).Should().BeNull();
    }
}
