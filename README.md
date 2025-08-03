# BlazorLoginProject

Una aplicación Blazor WebAssembly que demuestra diferentes bibliotecas de componentes UI para funcionalidad de login, construida con .NET 8.

## Descripción General

Este proyecto muestra múltiples implementaciones de login utilizando diferentes bibliotecas de componentes Blazor:
- **Radzen Blazor** - Componentes modernos y ricos en características
- **Blazorise** - Biblioteca de componentes basada en Bootstrap
- **Fluent UI 2** - Componentes del sistema de diseño de Microsoft

## Características

- ?? Múltiples implementaciones de interfaces de login
- ?? Comparación de tres bibliotecas de componentes UI diferentes
- ?? Diseño responsivo con Bootstrap
- ? Blazor WebAssembly para ejecución del lado del cliente
- ?? Soporte para .NET 8
- ?? Iconos Material Icons y FontAwesome

## Stack Tecnológico

- **.NET 8.0** - Framework objetivo
- **Blazor WebAssembly** - Framework web del lado del cliente
- **Bootstrap** - Framework CSS para diseño responsivo
- **Radzen Blazor** (v5.2.10) - Biblioteca de componentes UI
- **Blazorise** (v1.6.1) - Componentes basados en Bootstrap
- **Microsoft Fluent UI** (v3.7.8) - Sistema de diseño de Microsoft
- **FontAwesome** - Biblioteca de iconos
- **Material Icons** - Iconos de Google

## Primeros Pasos

### Prerrequisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Un navegador web moderno que soporte WebAssembly

### Instalación

1. Clona el repositorio:
```bash
git clone <url-del-repositorio>
cd BlazorLoginProject
```

2. Restaura las dependencias:
```bash
dotnet restore
```

3. Ejecuta la aplicación:
```bash
dotnet run
```

4. Abre tu navegador y navega a la URL mostrada en la consola

## Estructura del Proyecto

```
BlazorLoginProject/
??? Pages/
?   ??? Home.razor              # Página principal con navegación
?   ??? RadzenLogin.razor       # Página de login usando componentes Radzen
?   ??? BlazorizeLogin.razor    # Página de login usando componentes Blazorise
?   ??? FluentUI2.razor         # Página de login usando componentes Fluent UI
??? Layout/                     # Componentes de layout
??? wwwroot/                    # Archivos estáticos
?   ??? css/                    # Hojas de estilo
?   ??? index.html              # Página HTML principal
?   ??? favicon.png             # Icono del sitio
??? Program.cs                  # Punto de entrada de la aplicación
??? _Imports.razor              # Declaraciones using globales
??? App.razor                   # Componente raíz de la aplicación
??? BlazorLoginProject.csproj   # Archivo del proyecto
```

## Uso

### Navegación

La aplicación inicia con una página de inicio que proporciona navegación a tres implementaciones diferentes de login:

1. **Radzen Login** (`/radzen-login`) - Utiliza componentes Radzen
2. **Blazorise Login** (`/blazorize-login`) - Utiliza componentes Blazorise
3. **Fluent UI 2 Login** (`/fluentui-login`) - Utiliza componentes Fluent UI

### Credenciales de Demostración

Para propósitos de demostración, todos los formularios de login aceptan:
- **Usuario:** `admin`
- **Contraseña:** `admin`

Un login exitoso navegará a una página en blanco (`/blank`).

## Descripción de las Bibliotecas de Componentes

### Radzen Blazor
- Conjunto rico de componentes de visualización de datos y formularios
- Apariencia profesional con múltiples temas
- Excelente para aplicaciones con muchos datos
- Componentes utilizados: `RadzenTextBox`, `RadzenPassword`, `RadzenButton`

### Blazorise
- Componentes basados en Bootstrap con estilos familiares
- Fácil de usar para desarrolladores familiarizados con Bootstrap
- Buena integración con proyectos Bootstrap existentes
- Componentes utilizados: `TextEdit`, `InputText`, `Button`

### Fluent UI 2
- Sistema de diseño más reciente de Microsoft
- Componentes modernos y accesibles
- Consistente con aplicaciones de Microsoft 365
- Componentes utilizados: `FluentTextField`, `FluentButton`
- Utiliza Material Icons para iconografía

## Desarrollo

### Agregar Nuevas Páginas

1. Crea un nuevo archivo `.razor` en la carpeta `Pages`
2. Agrega la directiva `@page` con tu ruta
3. Implementa la lógica de tu componente en el bloque `@code`

### Estilos

- Los estilos globales están en `wwwroot/css/`
- Los estilos específicos de componentes se pueden agregar usando aislamiento CSS
- Las clases de Bootstrap están disponibles en toda la aplicación

## Compilación y Despliegue

### Compilación de Desarrollo
```bash
dotnet build
```

### Compilación de Producción
```bash
dotnet publish -c Release
```

La salida estará en `bin/Release/net8.0/publish/wwwroot/` y puede ser desplegada en cualquier servicio de hosting web estático.

## Características Técnicas

- **Nullable habilitado** para mejor detección de errores
- **Using implícitos** para menos código repetitivo
- **Inyección de dependencias** para NavigationManager y otros servicios
- **Validación de formularios** con EditForm
- **Navegación programática** entre páginas
- **Manejo de eventos de teclado** (Enter para submit)

## Contribuir

1. Haz fork del repositorio
2. Crea una rama de características
3. Realiza tus cambios
4. Prueba exhaustivamente
5. Envía un pull request

## Licencia

Este proyecto es para propósitos de demostración. Por favor, verifica las licencias individuales de las bibliotecas de componentes para uso comercial.

## Soporte

Para problemas y preguntas:
- Revisa la documentación de las respectivas bibliotecas UI
- Consulta los repositorios GitHub de las bibliotecas de componentes
- Crea un issue en este repositorio para problemas específicos del proyecto