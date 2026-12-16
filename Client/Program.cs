using AquaSolution.Client;
using AquaSolution.Client.Common;
using AquaSolution.Client.Common.GetInitial_helpers;
using AquaSolution.Client.Services;
using Blazored.SessionStorage;
using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;

var builder = WebAssemblyHostBuilder.CreateDefault(args);

builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// ================= HTTP CLIENT =================
builder.Services.AddTransient<AuthMessageHandler>();

builder.Services.AddScoped(sp =>
    new HttpClient
    {
        BaseAddress = new Uri(builder.HostEnvironment.BaseAddress)
    });

// ================= AUTH =================
builder.Services.AddBlazoredSessionStorage();
builder.Services.AddBlazoredLocalStorage();

builder.Services.AddAuthorizationCore();

builder.Services.AddScoped<CustomAuthenticationStateProvider>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp =>
    sp.GetRequiredService<CustomAuthenticationStateProvider>());

// ================= UI + SERVICE =================
builder.Services.AddAntDesign();
builder.Services.AddScoped<PermissionService>();
builder.Services.AddScoped<GetInitial>();
builder.Services.AddScoped<ItsmRealtimeClientService>();
await builder.Build().RunAsync();
