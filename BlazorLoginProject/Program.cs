// Este archivo configura y construye la aplicación Blazor WebAssembly,
// registrando los servicios necesarios y añadiendo los componentes raíz.

// Importaciones necesarias para Blazor y los componentes utilizados
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Blazorise;
using Blazorise.Bootstrap;
using Blazorise.Icons.FontAwesome;
using BlazorLoginProject;
using Microsoft.Fast.Components.FluentUI;

// Crear la instancia principal de la aplicación Blazor WebAssembly
var builder = WebAssemblyHostBuilder.CreateDefault(args);

// Añadir el componente raíz de la aplicación (App) al DOM en el elemento con el ID 'app'
builder.RootComponents.Add<App>("#app");

// Añadir el componente HeadOutlet, que maneja la inyección de contenido en la etiqueta <head>
builder.RootComponents.Add<HeadOutlet>("head::after");

// Configurar el servicio HttpClient para hacer peticiones HTTP, utilizando la dirección base del entorno del host
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) });

// Registrar el servicio de diálogos de Radzen para manejar los diálogos modales en la aplicación
builder.Services.AddScoped<Radzen.DialogService>();

// Configurar Blazorise con la opción de renderizado inmediato de componentes (Immediate)
builder.Services.AddBlazorise(options =>
{
    options.Immediate = true; // Esta opción fuerza a que los cambios en los componentes se reflejen de inmediato
});

// Añadir los proveedores de estilo de Bootstrap para Blazorise
builder.Services.AddBootstrapProviders();

// Añadir el paquete de iconos FontAwesome para Blazorise
builder.Services.AddFontAwesomeIcons();

// Añadir los componentes de Fluent UI para usarlos en la interfaz de usuario
builder.Services.AddFluentUIComponents();

// Construir y ejecutar la aplicación de forma asíncrona
await builder.Build().RunAsync();
