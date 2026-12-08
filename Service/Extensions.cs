using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Microsoft.Extensions.DependencyInjection;

namespace Service;

public static class Extensions
{
    public static IServiceCollection AddGitHubIntegration(
        this IServiceCollection services, Action<GitHubOptions> configureOptions)
    {
        services.Configure(configureOptions);
        services.AddScoped<IGitHubService, GitHubService>();
        return services;
    }
}
