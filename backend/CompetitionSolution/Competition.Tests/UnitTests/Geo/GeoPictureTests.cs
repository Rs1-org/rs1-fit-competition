using System.Reflection;
using Competition.Api.Controllers;
using Competition.Application.Commands.CountryCommands.Create;
using Competition.Application.Commands.CountryCommands.Update;
using Competition.Application.Commands.CountryCommands.Validators;
using Competition.Application.Commands.StadiumCommands.Create;
using Competition.Application.Commands.StadiumCommands.Update;
using Competition.Application.Commands.StadiumCommands.Validators;
using Competition.Application.Helpers;
using Competition.Application.Interfaces;
using Competition.Application.Services;
using Competition.Domain.Entities;
using Competition.Domain.Entities.MatchEntities;
using Competition.Tests.Infrastructure;
using FluentAssertions;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;
using CountryEntity = Competition.Domain.Entities.Country;

namespace Competition.Tests.UnitTests.Geo;

/// <summary>COMP-161: flag and stadium pictures are checked by content and size, and a failed save leaves no orphaned file.</summary>
public class GeoPictureTests : BaseUnitTest
{
    private static readonly byte[] PngHeader = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };

    private static IFormFile File(byte[] bytes, string fileName, string contentType) =>
        new FormFile(new MemoryStream(bytes), 0, bytes.Length, "Picture", fileName)
        {
            Headers = new HeaderDictionary(),
            ContentType = contentType
        };

    private static IFormFile Png() => File(PngHeader, "flag.png", "image/png");

    // Windows executable ("MZ" header) renamed to .png and sent as image/png.
    private static IFormFile RenamedExe() => File(new byte[] { 0x4D, 0x5A, 0x90, 0x00, 0x03, 0x00, 0x00, 0x00 }, "flag.png", "image/png");

    private static IFormFile TooLarge()
    {
        var bytes = new byte[GalleryRules.MaxBytes + 1];
        PngHeader.CopyTo(bytes, 0);
        return File(bytes, "flag.png", "image/png");
    }

    // ---------- Validators ----------

    public static IEnumerable<object[]> PictureValidators()
    {
        yield return new object[] { (Func<IFormFile?, bool>)(p => new CreateCountryCommandValidator().Validate(new CreateCountryCommands { Name = "Bosnia", Picture = p }).IsValid) };
        yield return new object[] { (Func<IFormFile?, bool>)(p => new UpdateCountryCommandValidator().Validate(new UpdateCountryCommands { Slug = "bosnia", Name = "Bosnia", Picture = p }).IsValid) };
        yield return new object[] { (Func<IFormFile?, bool>)(p => new CreateStadiumCommandValidator().Validate(ValidCreateStadium(p)).IsValid) };
        yield return new object[] { (Func<IFormFile?, bool>)(p => new UpdateStadiumCommandValidator().Validate(ValidUpdateStadium(p)).IsValid) };
    }

    private static CreateStadiumCommand ValidCreateStadium(IFormFile? picture) => new()
    {
        Name = "Koševo", Capacity = 30000, CityPublicId = new string('a', 32),
        DateOfConstruction = new DateTime(1947, 1, 1), GeoDescription = "Sarajevo", Latitude = 43.87m, Longitude = 18.41m,
        Picture = picture
    };

    private static UpdateStadiumCommand ValidUpdateStadium(IFormFile? picture) => new()
    {
        Slug = "kosevo", Name = "Koševo", Capacity = 30000, CityPublicId = new string('a', 32),
        DateOfConstruction = new DateTime(1947, 1, 1), GeoDescription = "Sarajevo", Latitude = 43.87m, Longitude = 18.41m,
        Picture = picture
    };

    [Theory]
    [MemberData(nameof(PictureValidators))]
    public void Validator_RenamedExe_ShouldFail(Func<IFormFile?, bool> isValid) =>
        isValid(RenamedExe()).Should().BeFalse();

    [Theory]
    [MemberData(nameof(PictureValidators))]
    public void Validator_FileOverLimit_ShouldFail(Func<IFormFile?, bool> isValid) =>
        isValid(TooLarge()).Should().BeFalse();

    [Theory]
    [MemberData(nameof(PictureValidators))]
    public void Validator_RealPngOrNoPicture_ShouldPass(Func<IFormFile?, bool> isValid)
    {
        isValid(Png()).Should().BeTrue();
        isValid(null).Should().BeTrue();
    }

    [Fact]
    public void Validator_RenamedExe_ShouldReportContentError()
    {
        var result = new CreateCountryCommandValidator().Validate(new CreateCountryCommands { Name = "Bosnia", Picture = RenamedExe() });

        result.Errors.Should().ContainSingle(e => e.ErrorMessage == "File content is not a supported image.");
    }

    // ---------- Endpoints ----------

    [Theory]
    [InlineData(typeof(CountryController), nameof(CountryController.CreateCountry))]
    [InlineData(typeof(CountryController), nameof(CountryController.UpdateCountry))]
    [InlineData(typeof(StadiumController), nameof(StadiumController.CreateStadium))]
    [InlineData(typeof(StadiumController), nameof(StadiumController.UpdateStadium))]
    public void PictureEndpoint_ShouldHaveRequestSizeLimit(Type controller, string action)
    {
        var attribute = controller.GetMethod(action)!.GetCustomAttribute<RequestSizeLimitAttribute>();

        attribute.Should().NotBeNull();
    }

    // ---------- Failed save cleanup ----------

    private readonly Mock<IUnitOfWork> _unitOfWork = new();
    private readonly Mock<IImageService> _images = new();

    private void UploadReturns(string url) =>
        _images.Setup(i => i.UploadImageAsync(It.IsAny<IFormFile>(), It.IsAny<CancellationToken>())).ReturnsAsync(url);

    private void SaveFails() =>
        _unitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("db down"));

    [Fact]
    public async Task CreateCountry_SaveFails_ShouldDeleteUploadedFlag()
    {
        MapperMock.Setup(m => m.Map<CountryEntity>(It.IsAny<CreateCountryCommands>()))
            .Returns(new CountryEntity { Name = "Bosnia", Slug = "bosnia" });
        UploadReturns("https://blob/new.png");
        SaveFails();
        var handler = new CreateCountryCommandHandler(Mapper, Mock.Of<ICountry>(), _unitOfWork.Object, _images.Object);

        var act = () => handler.Handle(new CreateCountryCommands { Name = "Bosnia", Picture = Png() }, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _images.Verify(i => i.DeleteImageAsync("https://blob/new.png", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task CreateStadium_SaveFails_ShouldDeleteUploadedPicture()
    {
        MapperMock.Setup(m => m.Map<GeoData>(It.IsAny<CreateStadiumCommand>())).Returns(new GeoData());
        MapperMock.Setup(m => m.Map<Stadium>(It.IsAny<CreateStadiumCommand>()))
            .Returns(new Stadium { Name = "Koševo", Slug = "kosevo" });
        UploadReturns("https://blob/new.png");
        SaveFails();
        var handler = new CreateStadiumCommandHandler(Mock.Of<IStadium>(), Mapper, _unitOfWork.Object, _images.Object, new AlwaysFoundLookup());

        var act = () => handler.Handle(ValidCreateStadium(Png()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _images.Verify(i => i.DeleteImageAsync("https://blob/new.png", It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task UpdateStadium_SaveFails_ShouldDeleteNewAndKeepOldPicture()
    {
        var stadium = new Stadium { Id = Guid.NewGuid(), Name = "Koševo", Slug = "kosevo", PictureUrl = "https://blob/old.png" };
        var stadiums = new Mock<IStadium>();
        stadiums.Setup(s => s.GetBySlugAsync("kosevo", It.IsAny<CancellationToken>())).ReturnsAsync(stadium);
        UploadReturns("https://blob/new.png");
        SaveFails();
        var handler = new UpdateStadiumCommandHandler(Mapper, stadiums.Object, Mock.Of<IGeoData>(), _unitOfWork.Object,
            _images.Object, new AlwaysFoundLookup());

        var act = () => handler.Handle(ValidUpdateStadium(Png()), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>();
        _images.Verify(i => i.DeleteImageAsync("https://blob/new.png", It.IsAny<CancellationToken>()), Times.Once);
        _images.Verify(i => i.DeleteImageAsync("https://blob/old.png", It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task UpdateStadium_SaveSucceeds_ShouldDeleteOldPictureOnly()
    {
        var stadium = new Stadium { Id = Guid.NewGuid(), Name = "Koševo", Slug = "kosevo", PictureUrl = "https://blob/old.png" };
        var stadiums = new Mock<IStadium>();
        stadiums.Setup(s => s.GetBySlugAsync("kosevo", It.IsAny<CancellationToken>())).ReturnsAsync(stadium);
        UploadReturns("https://blob/new.png");
        var handler = new UpdateStadiumCommandHandler(Mapper, stadiums.Object, Mock.Of<IGeoData>(), _unitOfWork.Object,
            _images.Object, new AlwaysFoundLookup());

        await handler.Handle(ValidUpdateStadium(Png()), CancellationToken.None);

        stadium.PictureUrl.Should().Be("https://blob/new.png");
        _images.Verify(i => i.DeleteImageAsync("https://blob/old.png", It.IsAny<CancellationToken>()), Times.Once);
        _images.Verify(i => i.DeleteImageAsync("https://blob/new.png", It.IsAny<CancellationToken>()), Times.Never);
    }
}
