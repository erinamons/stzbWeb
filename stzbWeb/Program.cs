using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using stzbWeb;
using stzbWeb.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// 注册 HttpClient，从配置中读取 ApiBaseUrl
builder.Services.AddScoped(sp =>
{
    var config = sp.GetRequiredService<IConfiguration>();
    var baseUrl = config["ApiBaseUrl"] ?? builder.HostEnvironment.BaseAddress;
    return new HttpClient { BaseAddress = new Uri(baseUrl) };
});

// 其他服务注册...
builder.Services.AddSingleton<PlayerState>();
builder.Services.AddSingleton<BuildingService>();
builder.Services.AddScoped<GeneralService>();
builder.Services.AddScoped<PlayerSkillService>();

await builder.Build().RunAsync();