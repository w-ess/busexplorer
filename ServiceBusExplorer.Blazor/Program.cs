using ServiceBusExplorer.Blazor.Components;
using ServiceBusExplorer.Blazor.Services;

var construtor = WebApplication.CreateBuilder(args);

construtor.Services.AddSingleton<ServicoClienteServiceBus>();

construtor.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

var app = construtor.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
