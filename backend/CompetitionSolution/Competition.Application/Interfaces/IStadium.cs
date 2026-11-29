using Competition.Application.Common.Models;
using Competition.Domain.Entities.MatchEntities;

namespace Competition.Application.Interfaces;

public interface IStadium : IRepository<Stadium>
{
    Task<Stadium?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
    /// <summary>True when a live stadium other than <paramref name="excludeId"/> already uses the slug.</summary>
    Task<bool> SlugExistsAsync(string slug, Guid? excludeId, CancellationToken cancellationToken = default);
    Task<PagedResult<Stadium>> GetPagedFilteredAsync(StadiumListFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>Filtered + sorted, unpaged (export), with City, Country and GeoData, capped at <paramref name="maxRows"/>.</summary>
    Task<List<Stadium>> GetFilteredListAsync(StadiumListFilter filter, int maxRows, CancellationToken cancellationToken = default);
    /// <summary>Plural name of the first kind of live record that still references this stadium (matches, clubs, selections), or null when nothing does.</summary>
    Task<string?> GetLinkedRecordAsync(Guid id, CancellationToken cancellationToken = default);
}
