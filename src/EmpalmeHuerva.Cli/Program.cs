using EmpalmeHuerva.Cli;

var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "http://localhost:9006/";
using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };

await AppMenu.DisplayMenu(http);