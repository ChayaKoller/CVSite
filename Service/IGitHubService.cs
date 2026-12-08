using Service.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public interface IGitHubService
    {
        Task<List<RepositoryPortfolioDto>> GetPortfolioAsync();
        Task<IReadOnlyList<RepositorySearchResultDto>> SearchRepositoriesAsync(string? repoName, string? language, string? userName);
        Task<DateTimeOffset?> GetLastActivityDateAsync();
    }
}
