# CV Site – GitHub Portfolio API

An ASP.NET Core Web API (.NET 9) that exposes my GitHub portfolio and lets you search public repositories, using the [Octokit](https://github.com/octokit/octokit.net) library.

## Features

- **GET `/api/github/portfolio`** – returns my repositories with their languages, last commit, stars, pull request count and homepage link.
- **GET `/api/github/search`** – searches public repositories by name, language and/or user (all optional).
- **Smart caching** – the portfolio is kept in memory and refreshed only when there is new activity on my GitHub account, instead of on a fixed timer.

## Project structure

| Project | Purpose |
|---|---|
| `Service` | Class library with the GitHub logic (`IGitHubService`, `GitHubService`, DTOs, `GitHubOptions`) and an `AddGitHubIntegration` extension for DI registration. |
| `CVSite.Api` | Web API with the controller, Swagger, and `CachedGitHubService` – a decorator (registered with Scrutor) that adds the caching layer. |

## How the caching works

1. On every portfolio request, the API asks GitHub for the date of the latest user event (a single, lightweight call).
2. If that date matches the one stored with the cached data, the cached portfolio is returned.
3. Otherwise, the full portfolio is fetched again and stored together with the new activity date.

A sliding expiration frees the memory when the data is not requested for a while.

## Running locally

1. Create a GitHub personal access token.
2. Store your credentials with User Secrets (never in `appsettings.json`):
   ```bash
   cd CVSite.Api
   dotnet user-secrets set "GitHub:Username" "<your-username>"
   dotnet user-secrets set "GitHub:Token" "<your-token>"
   ```
3. Run the API and open Swagger:
   ```bash
   dotnet run --project CVSite.Api
   ```

## Tech stack

.NET 9 · ASP.NET Core Web API · Octokit · IMemoryCache · Scrutor · Swagger
