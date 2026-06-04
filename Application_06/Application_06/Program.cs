using Application_06;
using Application_06.Components;
using Application_06.Services;

var builder = WebApplication.CreateBuilder(args);

// 1. Add services to the dependency injection container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// 2. Register assignment services & configurations securely
builder.Services.AddSingleton<NotificationConfig>();
builder.Services.AddScoped<NotificationService>();

var app = builder.Build();

// 3. Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios.
    app.UseHsts();
}

app.UseHttpsRedirection();

// This ensures CSS, JS, images and custom font assets map properly
app.UseStaticFiles();
app.UseAntiforgery();

// 4. Map global routes directly to your root App component
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();