using Competition.Application.Common.Models;
using Competition.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Competition.Application.Interfaces
{
    public interface ICountry : IRepository<Country>
    {
        Task<Country?> GetBySlugAsync(string slug, CancellationToken cancellationToken = default);
        /// <summary>True when a live country other than <paramref name="excludeId"/> already uses the slug.</summary>
        Task<bool> SlugExistsAsync(string slug, Guid? excludeId, CancellationToken cancellationToken = default);
        Task<PagedResult<Country>> GetPagedFilteredAsync(CountryListFilter filter, int page, int pageSize, CancellationToken cancellationToken = default);
        /// <summary>Filtered + sorted, unpaged (export), capped at <paramref name="maxRows"/>.</summary>
        Task<List<Country>> GetFilteredListAsync(CountryListFilter filter, int maxRows, CancellationToken cancellationToken = default);
        /// <summary>Plural name of the first kind of live record that still references this country (cities, competitions, selections), or null when nothing does.</summary>
        Task<string?> GetLinkedRecordAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
