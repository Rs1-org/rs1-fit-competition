using Competition.Application.Common.Models;
using Competition.Domain.Entities.MatchEntities;

namespace Competition.Application.Interfaces;

public interface IMatchStatus : IRepository<MatchStatus>
{
    Task<PagedResult<MatchStatus>> GetPagedOrderedAsync(int page, int pageSize, CancellationToken cancellationToken = default);
    /// <summary>Slug of the active status with this PublicId, or null when there is none.</summary>
    Task<string?> GetSlugByPublicIdAsync(string? publicId, CancellationToken cancellationToken = default);
}
