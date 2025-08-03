using BlazorCRUD.UI.Components;
using BlazorCRUD.UI.Data;
using BlazorCRUD.UI.Interfaces;
using BlazorCRUD.UI.Services;

var builder = WebApplication.CreateBuilder(args);

// Configurar la conexión SQL
var connectionString = builder.Configuration.GetConnectionString("SqlConnection");
if (string.IsNullOrEmpty(connectionString))
{
    throw new InvalidOperationException("La cadena de conexión 'SqlConnection' no está configurada.");
}
var sqlConnectionConfiguration = new SqlConfiguration(connectionString);
builder.Services.AddSingleton(sqlConnectionConfiguration);

// Add services to the container.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Agregar el servicio IFilmService
builder.Services.AddScoped<IFilmService, FilmService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
