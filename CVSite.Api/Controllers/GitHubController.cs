using Microsoft.AspNetCore.Mvc;
using Service;
using Service.Dtos;

namespace CVSite.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GitHubController : ControllerBase
{
    private readonly IGitHubService _gitHubService;

    public GitHubController(IGitHubService gitHubService)
    {
        _gitHubService = gitHubService;
    }

    [HttpGet("portfolio")]
    public async Task<ActionResult<List<RepositoryPortfolioDto>>> GetPortfolio()
    => Ok(await _gitHubService.GetPortfolioAsync());
    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<RepositorySearchResultDto>>> Search(
    [FromQuery] string? repoName,
    [FromQuery] string? language,
    [FromQuery] string? userName)
    {
        try
        {
            var results = await _gitHubService.SearchRepositoriesAsync(repoName, language, userName);
            return Ok(results);
        }
        catch (Octokit.ApiValidationException ex)
        {
            var details = ex.ApiError?.Errors?.Select(e => e.Message);
            return BadRequest(new { error = ex.Message, details });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
