using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using stzbWeb;
using stzbWeb.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Configuration;
using System;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

builder.Services.AddScoped(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var baseUrl = config["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
    return new HttpClient { BaseAddress = new Uri(baseUrl) };
});

builder.Services.AddScoped<GameDataService>();
builder.Services.AddScoped<PlayerState>();
builder.Services.AddScoped<BuildingService>();
builder.Services.AddScoped<GeneralService>();
builder.Services.AddScoped<PlayerSkillService>();

await builder.Build().RunAsync();