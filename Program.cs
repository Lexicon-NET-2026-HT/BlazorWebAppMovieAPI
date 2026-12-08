using BlazorWebAppMovieAPI.Components;
using BlazorWebAppMovieAPI.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Registrerar en namngiven HttpClient som kan användas för att anropa Movie API
// "MovieAPI" är bara ett logiskt namn som vi använder när vi skapar klienten.
builder.Services.AddHttpClient("MovieApi", client =>
{
    // Ange basadressen för Movie API. Detta är den URL som klienten kommer att använda
    // för att skicka HTTP-förfrågningar. Alltså den address som klienten kommer att använda för att anropa Movie API.
    client.BaseAddress = new Uri("https://localhost:7068/");

    // Bra standardinställning för ett JSON-baserat API.
    client.DefaultRequestHeaders.Accept.Add(
        new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});

// Registrerar vår egna tjänst som Blazor-komponenterna kan injicera.
builder.Services.AddScoped<MovieApiService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

// Middleware för skydd mot förfalskning (UseAntiforgery)
// upprätthåller skydd mot förfalskning vid formulärbearbetning:
app.UseAntiforgery();

// Registrerar statiska resurser (CSS, JS, bilder) som kan användas av Razor Components
app.MapStaticAssets();

// Registrerar Razor Components och anger att de ska renderas interaktivt på servern
// AddInteractiveServerRenderMode() gör att komponenterna kan interagera
// med användaren i realtid.
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Appen körs genom att anropa Run på WebApplication
app.Run();
