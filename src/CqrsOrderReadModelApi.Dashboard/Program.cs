using CqrsOrderReadModelApi.Dashboard.Components;
using CqrsOrderReadModelApi.Dashboard.Configuration;
using CqrsOrderReadModelApi.Dashboard.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services
    .AddOptions<DashboardApiOptions>()
    .Bind(builder.Configuration.GetSection(DashboardApiOptions.SectionName));
builder.Services.AddHttpClient<OrderFlowApiClient>();

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
