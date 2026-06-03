using Microsoft.AspNetCore.Authentication.Cookies;
using ProjetoGS.Web.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Cookie authentication with Claims (Requirement 10). Unauthenticated or
// access-denied requests redirect to /Auth/Login; the auth cookie lasts 60
// minutes (Requirements 10.1, 11.6).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Auth/Login";
        options.AccessDeniedPath = "/Auth/Login";
        options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
    });
builder.Services.AddAuthorization();

// Typed HttpClient services consume the ApiService exclusively over HTTP.
// The base address uses Aspire service discovery ("apiservice"); the 30-second
// timeout satisfies Requirement 9.1. (Requirements 9.1, 9.2, 9.3)
static void ConfigureApiClient(HttpClient client)
{
    client.BaseAddress = new Uri("https+http://apiservice");
    client.Timeout = TimeSpan.FromSeconds(30);
}

builder.Services.AddHttpClient<ITecnologiaService, TecnologiaService>(ConfigureApiClient);
builder.Services.AddHttpClient<ICategoriaService, CategoriaService>(ConfigureApiClient);
builder.Services.AddHttpClient<IUsuarioService, UsuarioService>(ConfigureApiClient);
builder.Services.AddHttpClient<IStatsService, StatsService>(ConfigureApiClient);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();


app.Run();
