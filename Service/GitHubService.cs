using Microsoft.Extensions.Options;
using Octokit;
using Service.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service;

public class GitHubService : IGitHubService
{
    private readonly GitHubClient _client;
    private readonly GitHubOptions _options;
    private readonly GitHubClient _publicClient;


    public GitHubService(IOptions<GitHubOptions> options)
    {
        _options = options.Value;
        _client = new GitHubClient(new ProductHeaderValue("CVSite"))
        {
            Credentials = new Credentials(_options.Token)
        };
        _publicClient = new GitHubClient(new ProductHeaderValue("CVSite"));
    }
    public async Task<List<RepositoryPortfolioDto>> GetPortfolioAsync()
    {
        var repos = await _client.Repository.GetAllForCurrent();
        var tasks = repos.Select(BuildDtoAsync);
        return (await Task.WhenAll(tasks)).ToList();
    }

    private async Task<RepositoryPortfolioDto> BuildDtoAsync(Repository repo)
    {
        var owner = repo.Owner.Login;

        var languages = await _client.Repository.GetAllLanguages(owner, repo.Name);

        var pulls = await _client.PullRequest.GetAllForRepository(owner, repo.Name,
            new PullRequestRequest { State = ItemStateFilter.All });

        DateTimeOffset? lastCommit = null;
        try
        {
            var commits = await _client.Repository.Commit.GetAll(owner, repo.Name,
                new ApiOptions { PageSize = 1, PageCount = 1 });
            lastCommit = commits.FirstOrDefault()?.Commit.Author.Date;
        }
        catch (ApiException)
        {
            // repository ריק (בלי commits) - GitHub מחזיר שגיאה 409
        }

        return new RepositoryPortfolioDto
        {
            Name = repo.Name,
            Description = repo.Description,
            HtmlUrl = repo.HtmlUrl,
            Homepage = repo.Homepage,
            Stars = repo.StargazersCount,
            PullRequestsCount = pulls.Count,
            LastCommitDate = lastCommit,
            Languages = languages.Select(l => l.Name).ToList()
        };
    }
    public async Task<IReadOnlyList<RepositorySearchResultDto>> SearchRepositoriesAsync(
    string? repoName, string? language, string? userName)
    {
        if (string.IsNullOrWhiteSpace(repoName) &&
            string.IsNullOrWhiteSpace(language) &&
            string.IsNullOrWhiteSpace(userName))
            throw new ArgumentException("יש לספק לפחות קריטריון חיפוש אחד");

        var request = string.IsNullOrWhiteSpace(repoName)
            ? new SearchRepositoriesRequest()
            : new SearchRepositoriesRequest(repoName) { In = new[] { InQualifier.Name } };

        if (!string.IsNullOrWhiteSpace(language))
        {
            if (!Enum.TryParse<Language>(language, ignoreCase: true, out var lang))
                throw new ArgumentException($"שפה לא מוכרת: {language}");
            request.Language = lang;
        }

        if (!string.IsNullOrWhiteSpace(userName))
            request.User = userName;

        request.PerPage = 30;

        var result = await _publicClient.Search.SearchRepo(request);

        return result.Items.Select(r => new RepositorySearchResultDto
        {
            Name = r.Name,
            FullName = r.FullName,
            Owner = r.Owner.Login,
            Description = r.Description,
            Language = r.Language,
            Stars = r.StargazersCount,
            HtmlUrl = r.HtmlUrl,
            UpdatedAt = r.UpdatedAt
        }).ToList();
    }
    public async Task<DateTimeOffset?> GetLastActivityDateAsync()
    {
        var options = new ApiOptions
        {
            PageSize = 1,
            PageCount = 1
        };

        var events = await _client.Activity.Events
            .GetAllUserPerformed(_options.Username, options);

        return events.FirstOrDefault()?.CreatedAt;
    }
}