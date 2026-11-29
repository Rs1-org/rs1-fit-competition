using System.Text;
using Competition.Application.Commands.CityCommands.Create;
using Competition.Application.Commands.CityCommands.Import;
using Competition.Application.Commands.CityCommands.Update;
using Competition.Application.Commands.CountryCommands.Create;
using Competition.Application.Commands.CountryCommands.Update;
using Competition.Application.Commands.StadiumCommands.Create;
using Competition.Application.Commands.StadiumCommands.Import;
using Competition.Application.Commands.StadiumCommands.Update;
using Competition.Application.DTOs.CityDto;
using Competition.Application.DTOs.CountryDto;
using Competition.Application.Interfaces;
using Competition.Application.Services;
using Competition.Domain.Entities;
using Competition.Domain.Entities.MatchEntities;
using Competition.Infrastructure.Data;
using Competition.Infrastructure.Repositories;
using Competition.Infrastructure.Services;
using Competition.Tests.Infrastructure;
using FluentAssertions;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using NodaTime;
using Xunit;
using CityEntity = Competition.Domain.Entities.City;
using CountryEntity = Competition.Domain.Entities.Country;
using FluentValidationException = FluentValidation.ValidationException;

namespace Competition.Tests.UnitTests.Geo;

/// <summary>COMP-158: a country, city or stadium name whose slug is already taken is a business error, never a second unreachable record.</summary>
public class UniqueGeoSlugTests : BaseUnitTest
{
    private readonly Mock<ICountry> _countries = new();
    private readonly Mock<ICity> _cities = new();
    private readonly Mock<IStadium> _stadiums = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IImageService> _images = new();

    private void SlugTaken<T>(Mock<T> repo, string slug) where T : class
    {
        switch (repo)
        {
            case Mock<ICountry> c: c.Setup(r => r.SlugExistsAsync(slug, It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true); break;
            case Mock<ICity> c: c.Setup(r => r.SlugExistsAsync(slug, It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true); break;
            case Mock<IStadium> s: s.Setup(r => r.SlugExistsAsync(slug, It.IsAny<Guid?>(), It.IsAny<CancellationToken>())).ReturnsAsync(true); break;
        }
    }

    private void NothingSaved() => _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Never);

    // ---------- Create ----------

    [Fact]
    public async Task CreateCountry_TakenSlug_ShouldThrowBeforeUploadAndNotSave()
    {
        MapperMock.Setup(m => m.Map<CountryEntity>(It.IsAny<CreateCountryCommands>()))
            .Returns(new CountryEntity { Name = "Croatia", Slug = "croatia" });
        SlugTaken(_countries, "croatia");
        var handler = new CreateCountryCommandHandler(Mapper, _countries.Object, _unitOfWork.Object, _images.Object);

        var act = () => handler.Handle(new CreateCountryCommands { Name = "Croatia", Picture = Mock.Of<IFormFile>() }, CancellationToken.None);

        (await act.Should().ThrowAsync<FluentValidationException>()).Which.Errors.Should().ContainSingle(e => e.PropertyName == "Name");
        _images.Verify(i => i.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()), Times.Never);
        _countries.Verify(c => c.AddAsync(It.IsAny<CountryEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    [Fact]
    public async Task CreateCity_TakenSlug_ShouldThrowAndNotSave()
    {
        MapperMock.Setup(m => m.Map<GeoData>(It.IsAny<CreateCityCommand>())).Returns(new GeoData());
        MapperMock.Setup(m => m.Map<CityEntity>(It.IsAny<CreateCityCommand>()))
            .Returns(new CityEntity { Name = "Mostar", Slug = "mostar", CountryId = Guid.Empty, GeoDataId = Guid.Empty });
        SlugTaken(_cities, "mostar");
        var handler = new CreateCityCommandHandler(_cities.Object, Mapper, _unitOfWork.Object, new AlwaysFoundLookup());

        var act = () => handler.Handle(new CreateCityCommand { Name = "Mostar", CountryPublicId = "x" }, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidationException>();
        _cities.Verify(c => c.AddAsync(It.IsAny<CityEntity>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    [Fact]
    public async Task CreateStadium_TakenSlug_ShouldThrowBeforeUploadAndNotSave()
    {
        MapperMock.Setup(m => m.Map<GeoData>(It.IsAny<CreateStadiumCommand>())).Returns(new GeoData());
        MapperMock.Setup(m => m.Map<Stadium>(It.IsAny<CreateStadiumCommand>()))
            .Returns(new Stadium { Name = "Koševo", Slug = "kosevo" });
        SlugTaken(_stadiums, "kosevo");
        var handler = new CreateStadiumCommandHandler(_stadiums.Object, Mapper, _unitOfWork.Object, _images.Object, new AlwaysFoundLookup());

        var act = () => handler.Handle(new CreateStadiumCommand { Name = "Koševo", CityPublicId = "x", Picture = Mock.Of<IFormFile>() }, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidationException>();
        _images.Verify(i => i.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    // ---------- Update ----------

    [Fact]
    public async Task UpdateCountry_RenameToTakenSlug_ShouldThrowAndKeepOldName()
    {
        var country = new CountryEntity { Id = Guid.NewGuid(), Name = "Croatia", Slug = "croatia" };
        _countries.Setup(c => c.GetBySlugAsync("croatia", It.IsAny<CancellationToken>())).ReturnsAsync(country);
        _countries.Setup(c => c.SlugExistsAsync("serbia", country.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new UpdateCountryCommandHandler(Mapper, _countries.Object, _unitOfWork.Object, _images.Object,
            NullLogger<UpdateCountryCommandHandler>.Instance);

        var act = () => handler.Handle(new UpdateCountryCommands { Slug = "croatia", Name = "Serbia" }, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidationException>();
        country.Name.Should().Be("Croatia");
        country.Slug.Should().Be("croatia");
        NothingSaved();
    }

    [Fact]
    public async Task UpdateCity_RenameToTakenSlug_ShouldThrowAndNotSave()
    {
        var city = new CityEntity { Id = Guid.NewGuid(), Name = "Mostar", Slug = "mostar", CountryId = Guid.Empty, GeoDataId = Guid.Empty };
        _cities.Setup(c => c.GetBySlugAsync("mostar", It.IsAny<CancellationToken>())).ReturnsAsync(city);
        _cities.Setup(c => c.SlugExistsAsync("sarajevo", city.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new UpdateCityCommandHandler(Mapper, _cities.Object, _unitOfWork.Object, new AlwaysFoundLookup());

        var act = () => handler.Handle(new UpdateCityCommands { Slug = "mostar", Name = "Sarajevo" }, CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidationException>();
        city.Slug.Should().Be("mostar");
        NothingSaved();
    }

    [Fact]
    public async Task UpdateCity_SameName_ShouldExcludeItselfAndSave()
    {
        var city = new CityEntity { Id = Guid.NewGuid(), Name = "Mostar", Slug = "mostar", CountryId = Guid.Empty, GeoDataId = Guid.Empty };
        _cities.Setup(c => c.GetBySlugAsync("mostar", It.IsAny<CancellationToken>())).ReturnsAsync(city);
        MapperMock.Setup(m => m.Map<CityNameDto>(It.IsAny<CityEntity>())).Returns(new CityNameDto { Name = "Mostar" });
        var handler = new UpdateCityCommandHandler(Mapper, _cities.Object, _unitOfWork.Object, new AlwaysFoundLookup());

        await handler.Handle(new UpdateCityCommands { Slug = "mostar", Name = "Mostar", Population = 100000 }, CancellationToken.None);

        _cities.Verify(c => c.SlugExistsAsync("mostar", city.Id, It.IsAny<CancellationToken>()), Times.Once);
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStadium_RenameToTakenSlug_ShouldThrowBeforeUploadAndNotSave()
    {
        var stadium = new Stadium { Id = Guid.NewGuid(), Name = "Grbavica", Slug = "grbavica" };
        _stadiums.Setup(s => s.GetBySlugAsync("grbavica", It.IsAny<CancellationToken>())).ReturnsAsync(stadium);
        _stadiums.Setup(s => s.SlugExistsAsync("kosevo", stadium.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);
        var handler = new UpdateStadiumCommandHandler(Mapper, _stadiums.Object, Mock.Of<IGeoData>(), _unitOfWork.Object,
            _images.Object, new AlwaysFoundLookup());

        var act = () => handler.Handle(
            new UpdateStadiumCommand { Slug = "grbavica", Name = "Koševo", CityPublicId = "x", Picture = Mock.Of<IFormFile>() },
            CancellationToken.None);

        await act.Should().ThrowAsync<FluentValidationException>();
        stadium.Slug.Should().Be("grbavica");
        _images.Verify(i => i.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>()), Times.Never);
        NothingSaved();
    }

    // ---------- Repository ----------

    private static AppDbContext NewContext() =>
        new(new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase("UniqueSlug_" + Guid.NewGuid()).Options);

    [Fact]
    public async Task SlugExistsAsync_ShouldSkipItselfAndSoftDeletedRows()
    {
        await using var context = NewContext();
        var live = new CountryEntity { Name = "Croatia", Slug = "croatia" };
        var deleted = new CountryEntity { Name = "Yugoslavia", Slug = "yugoslavia", DeletedAt = SystemClock.Instance.GetCurrentInstant() };
        context.Countries.AddRange(live, deleted);
        await context.SaveChangesAsync();
        var repository = new CountryRepository(context);

        (await repository.SlugExistsAsync("croatia", null)).Should().BeTrue();
        (await repository.SlugExistsAsync("croatia", live.Id)).Should().BeFalse("a record never clashes with itself");
        (await repository.SlugExistsAsync("yugoslavia", null)).Should().BeFalse("a soft-deleted slug can be used again");
    }

    // ---------- Import ----------

    private static IFormFile Csv(string content)
    {
        var bytes = Encoding.UTF8.GetBytes(content);
        var file = new Mock<IFormFile>();
        file.Setup(f => f.FileName).Returns("data.csv");
        file.Setup(f => f.Length).Returns(bytes.Length);
        file.Setup(f => f.OpenReadStream()).Returns(() => new MemoryStream(bytes));
        return file.Object;
    }

    private static async Task<AppDbContext> SeedSarajevoAsync()
    {
        var context = NewContext();
        var bosnia = new CountryEntity { Name = "Bosnia and Herzegovina", Slug = "bosnia-and-herzegovina" };
        var sarajevo = new CityEntity { Name = "Sarajevo", Slug = "sarajevo", Country = bosnia, GeoData = new GeoData(), CountryId = Guid.Empty, GeoDataId = Guid.Empty };
        context.Stadiums.Add(new Stadium { Name = "Koševo", Slug = "kosevo", City = sarajevo, GeoData = new GeoData() });
        await context.SaveChangesAsync();
        return context;
    }

    [Fact]
    public async Task ImportCities_ExistingAndRepeatedNames_ShouldReportRowsAndSaveNothing()
    {
        await using var context = await SeedSarajevoAsync();
        const string csv = "Name,Country,Population,Latitude,Longitude\r\n" +
                           "Mostar,Bosnia and Herzegovina,100000,43.34,17.81\r\n" +
                           "Sarajevo,Bosnia and Herzegovina,300000,43.85,18.41\r\n" +
                           "mostar,Bosnia and Herzegovina,100000,43.34,17.81\r\n";
        var handler = new ImportCitiesCommandHandler(new CityRepository(context), new CountryRepository(context),
            new TabularFileService(), new UnitOfWork(context));

        var result = await handler.Handle(new ImportCitiesCommand { File = Csv(csv) }, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Errors.Select(e => (e.Row, e.Column)).Should().Equal((3, "Name"), (4, "Name"));
        (await context.Cities.CountAsync()).Should().Be(1);
    }

    [Fact]
    public async Task ImportStadiums_ExistingAndRepeatedNames_ShouldReportRowsAndSaveNothing()
    {
        await using var context = await SeedSarajevoAsync();
        const string csv = "Name,City,Country,Capacity,DateOfConstruction,Latitude,Longitude,GeoDescription\r\n" +
                           "Grbavica,Sarajevo,Bosnia and Herzegovina,13000,1947-01-01,43.85,18.39,Home of Željezničar\r\n" +
                           "Kosevo,Sarajevo,Bosnia and Herzegovina,34000,1947-01-01,43.87,18.41,Olympic stadium\r\n" +
                           "Grbavica,Sarajevo,Bosnia and Herzegovina,13000,1947-01-01,43.85,18.39,Home of Željezničar\r\n";
        var handler = new ImportStadiumsCommandHandler(new StadiumRepository(context), new CityRepository(context),
            new TabularFileService(), new UnitOfWork(context));

        var result = await handler.Handle(new ImportStadiumsCommand { File = Csv(csv) }, CancellationToken.None);

        result.Success.Should().BeFalse();
        result.Errors.Select(e => (e.Row, e.Column)).Should().Equal((3, "Name"), (4, "Name"));
        (await context.Stadiums.CountAsync()).Should().Be(1);
    }
}
