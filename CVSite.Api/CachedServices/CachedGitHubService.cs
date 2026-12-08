using Microsoft.Extensions.Caching.Memory;
using Service;
using Service.Dtos;

namespace CVSite.Api.CachedServices
{
    public class CachedGitHubService : IGitHubService
    {
        private const string PortfolioCacheKey = "portfolio";

        private readonly IGitHubService _gitHubService;
        private readonly IMemoryCache _cache;

        public CachedGitHubService(IGitHubService gitHubService, IMemoryCache cache)
        {
            _gitHubService = gitHubService;
            _cache = cache;
        }

        public async Task<List<RepositoryPortfolioDto>> GetPortfolioAsync()
        {
            // 1. שאלה זולה: מתי הייתה הפעולה האחרונה ב-GitHub?
            var lastActivity = await _gitHubService.GetLastActivityDateAsync();

            // 2. אם יש מטמון ולא קרה כלום מאז - מחזירים ממנו
            if (_cache.TryGetValue(PortfolioCacheKey, out PortfolioCacheEntry? entry)
                && entry is not null
                && entry.LastActivityDate == lastActivity)
            {
                return entry.Portfolio;
            }

            // 3. אחרת - שולפים מחדש ושומרים יחד עם זמן הפעולה
            var portfolio = await _gitHubService.GetPortfolioAsync();
            var cacheOptions = new MemoryCacheEntryOptions()
    .SetSlidingExpiration(TimeSpan.FromMinutes(10));

            _cache.Set(PortfolioCacheKey,
                new PortfolioCacheEntry(portfolio, lastActivity),
                cacheOptions);

            return portfolio;
        }

        public Task<IReadOnlyList<RepositorySearchResultDto>> SearchRepositoriesAsync(
            string? repoName, string? language, string? userName)
            => _gitHubService.SearchRepositoriesAsync(repoName, language, userName);

        public Task<DateTimeOffset?> GetLastActivityDateAsync()
            => _gitHubService.GetLastActivityDateAsync();
    }
}