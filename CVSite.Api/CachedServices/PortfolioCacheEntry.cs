using Service.Dtos;

namespace CVSite.Api.CachedServices
{
    public record PortfolioCacheEntry(
        List<RepositoryPortfolioDto> Portfolio,
        DateTimeOffset? LastActivityDate);
}
