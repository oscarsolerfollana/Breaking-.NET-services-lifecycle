using DependencyInjectionLifetimes.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();

// ── Registro de servicios por ciclo de vida ───────────────────────────────────
// Transient: nueva instancia cada vez que se solicita.
builder.Services.AddTransient<ITransientService, TransientService>();

// Scoped: una instancia por scope (una por petición HTTP).
builder.Services.AddScoped<IScopedService, ScopedService>();

// Singleton: una única instancia para toda la aplicación.
builder.Services.AddSingleton<ISingletonService, SingletonService>();
// ─────────────────────────────────────────────────────────────────────────────

// ── Experimento: resolver un Scoped desde el ROOT provider ────────────────────
// Activar con:  dotnet run -- --RootScopeExperiment=true [--ValidateScopes=true]
// Si el experimento está activo, la app imprime el resultado y termina sin
// levantar el servidor web.
var rootScopeExperiment = builder.Configuration.GetValue<bool>("RootScopeExperiment");
var validateScopes = builder.Configuration.GetValue<bool>("ValidateScopes");
if (rootScopeExperiment)
{
    // En Development ValidateScopes está activo por defecto; aquí lo fijamos
    // explícitamente al valor que queremos probar.
    builder.Host.UseDefaultServiceProvider(options => options.ValidateScopes = validateScopes);
}
// ─────────────────────────────────────────────────────────────────────────────

var app = builder.Build();

if (rootScopeExperiment)
{
    Console.WriteLine($"[root-scope] Environment   = {app.Environment.EnvironmentName}");
    Console.WriteLine($"[root-scope] ValidateScopes = {validateScopes}");
    try
    {
        var resolucion1 = app.Services.GetRequiredService<IScopedService>();
        var resolucion2 = app.Services.GetRequiredService<IScopedService>();
        Console.WriteLine($"[root-scope] resolucion1    = {resolucion1.InstanceId}");
        Console.WriteLine($"[root-scope] resolucion2    = {resolucion2.InstanceId}");
        Console.WriteLine($"[root-scope] sonIguales     = {resolucion1.InstanceId == resolucion2.InstanceId}");
    }
    catch (InvalidOperationException ex)
    {
        Console.WriteLine($"[root-scope] {ex.GetType().FullName}: {ex.Message}");
    }
    return;
}

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

