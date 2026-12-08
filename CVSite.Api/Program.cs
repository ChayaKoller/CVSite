using CVSite.Api.CachedServices;
using Service;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Swagger: generates API documentation and a UI page for testing the endpoints
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();


builder.Services.AddGitHubIntegration(options =>
    builder.Configuration.GetSection("GitHub").Bind(options));
builder.Services.AddMemoryCache();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
