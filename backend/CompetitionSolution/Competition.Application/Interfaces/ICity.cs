using Competition.Application.Common.Models;
using Competition.Application.DTOs.CityDto;
using Competition.Domain.Entities;

namespace Competition.Application.Interfaces;

public interface ICity : IRepository<City>
{
    Task<City?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>True when a live city other than <paramref name="excludeId"/> already uses the slug.</summary>
    Task<bool> SlugExistsAsync(string slug, Guid? excludeId, CancellationToken cancellationToken = default);
    Task<List<City>> GetAllByCountryAsync(Guid id, CancellationToken cancellationToken = default);
    Task<PagedResult<City>> GetPagedByCountryAsync(Guid countryId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<PagedResult<City>> GetPagedFilteredAsync(CityListFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>Filtered + sorted, unpaged (export), with Country and GeoData, capped at <paramref name="maxRows"/>.</summary>
    Task<List<City>> GetFilteredListAsync(CityListFilter filter, int maxRows, CancellationToken cancellationToken = default);
    /// <summary>Plural name of the first kind of live record that still references this city (stadiums, clubs), or null when nothing does.</summary>
    Task<string?> GetLinkedRecordAsync(Guid id, CancellationToken cancellationToken = default);
}