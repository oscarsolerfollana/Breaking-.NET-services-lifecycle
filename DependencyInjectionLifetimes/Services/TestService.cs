namespace DependencyInjectionLifetimes.Services
{
    // ── Interfaz base compartida ──────────────────────────────────────────────
    public interface ILifetimeService
    {
        /// <summary>Identificador único generado al crear la instancia.</summary>
        Guid InstanceId { get; }

        /// <summary>Nombre del ciclo de vida registrado.</summary>
        string Lifetime { get; }
    }

    // ── Transient ─────────────────────────────────────────────────────────────
    // Cada vez que se solicita al contenedor se crea una instancia NUEVA.
    public interface ITransientService : ILifetimeService { }

    public class TransientService : ITransientService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
        public string Lifetime => "Transient";
    }

    // ── Scoped ────────────────────────────────────────────────────────────────
    // Se crea UNA instancia por scope (por petición HTTP en ASP.NET Core).
    // Scopes distintos producen instancias distintas.
    public interface IScopedService : ILifetimeService { }

    public class ScopedService : IScopedService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
        public string Lifetime => "Scoped";
    }

    // ── Singleton ─────────────────────────────────────────────────────────────
    // Se crea UNA única instancia para toda la vida de la aplicación.
    // Siempre se devuelve la misma independientemente del scope.
    public interface ISingletonService : ILifetimeService { }

    public class SingletonService : ISingletonService
    {
        public Guid InstanceId { get; } = Guid.NewGuid();
        public string Lifetime => "Singleton";
    }
}
