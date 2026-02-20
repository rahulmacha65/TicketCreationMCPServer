
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TicketCreationMCPServer;

var builder = Host.CreateApplicationBuilder(args); 

builder.Configuration.Sources.Clear();

builder.Configuration.
    SetBasePath(AppContext.BaseDirectory).
    AddJsonFile("appsettings.json", optional: false, reloadOnChange: true).
    AddUserSecrets<Program>().
    AddEnvironmentVariables();

var planeApiKey = builder.Configuration["PlaneApiKey"];
var baseUrl = builder.Configuration["BaseUrl"];
var workspace = builder.Configuration["Workspace"];
var projectId = builder.Configuration["ProjectId"];

if(string.IsNullOrEmpty(planeApiKey) || string.IsNullOrEmpty(baseUrl) || string.IsNullOrEmpty(workspace) || string.IsNullOrEmpty(projectId))
{
    throw new InvalidOperationException("PlaneApiKey, BaseUrl, Workspace and ProjectId must be provided in configuration.");
}

builder.Services.AddHttpClient();
builder.Services.AddSingleton(s => {
    var httpClientFactory = s.GetRequiredService<IHttpClientFactory>();
    return new PlaneApiService(httpClientFactory, baseUrl, workspace, planeApiKey, projectId);
});

builder.Services.AddMcpServer().WithStdioServerTransport().WithToolsFromAssembly();

await builder.Build().RunAsync();