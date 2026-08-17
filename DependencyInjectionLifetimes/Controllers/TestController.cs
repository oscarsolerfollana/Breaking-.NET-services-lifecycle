using DependencyInjectionLifetimes.Services;
using Microsoft.AspNetCore.Mvc;

namespace DependencyInjectionLifetimes.Controllers
{
    /// <summary>
    /// Laboratorio educativo de ciclos de vida de Inyección de Dependencias.
    ///
    /// Endpoints disponibles:
    ///   GET /test/transient  → Demuestra que Transient crea una instancia nueva cada vez.
    ///   GET /test/scoped     → Demuestra que Scoped reutiliza la misma instancia por petición.
    ///   GET /test/singleton  → Demuestra que Singleton siempre devuelve la misma instancia.
    ///   GET /test/scopes     → Compara el comportamiento al crear scopes manualmente.
    ///   GET /test/all        → Resumen de los tres ciclos de vida en una sola petición.
    /// </summary>
    [ApiController]
    [Route("[controller]")]
    public class TestController : ControllerBase
    {
        // ASP.NET Core inyecta cada parámetro de forma independiente,
        // por eso recibimos dos instancias de cada tipo para comparar.
        private readonly ITransientService _transient1;
        private readonly ITransientService _transient2;
        private readonly IScopedService _scoped1;
        private readonly IScopedService _scoped2;
        private readonly ISingletonService _singleton1;
        private readonly ISingletonService _singleton2;
        private readonly IServiceScopeFactory _scopeFactory;

        public TestController(
            ITransientService transient1,
            ITransientService transient2,
            IScopedService scoped1,
            IScopedService scoped2,
            ISingletonService singleton1,
            ISingletonService singleton2,
            IServiceScopeFactory scopeFactory)
        {
            _transient1 = transient1;
            _transient2 = transient2;
            _scoped1 = scoped1;
            _scoped2 = scoped2;
            _singleton1 = singleton1;
            _singleton2 = singleton2;
            _scopeFactory = scopeFactory;
        }

        // ── GET /test/transient ───────────────────────────────────────────────
        /// <summary>
        /// TRANSIENT: Se crea una instancia NUEVA cada vez que se solicita al contenedor.
        /// Aunque las dos instancias se resuelvan dentro de la misma petición HTTP,
        /// sus IDs serán distintos.
        /// </summary>
        [HttpGet("transient")]
        public IActionResult GetTransient()
        {
            var sonIguales = _transient1.InstanceId == _transient2.InstanceId;
            return Ok(new
            {
                cicloDeVida = "🔄 TRANSIENT",
                descripcion = "Nueva instancia cada vez que se solicita al contenedor.",
                instancia1 = _transient1.InstanceId,
                instancia2 = _transient2.InstanceId,
                sonIguales,
                resultado = sonIguales
                    ? "✅ Misma instancia (inesperado)"
                    : "✅ Instancias DIFERENTES (comportamiento esperado)",
                explicacion = "Transient nunca reutiliza instancias. Cada resolución produce un objeto nuevo."
            });
        }

        // ── GET /test/scoped ──────────────────────────────────────────────────
        /// <summary>
        /// SCOPED: Se crea UNA instancia por scope. En ASP.NET Core cada petición
        /// HTTP es un scope, por lo que dentro de la misma petición ambas instancias
        /// serán el mismo objeto. En la siguiente petición se creará uno nuevo.
        /// </summary>
        [HttpGet("scoped")]
        public IActionResult GetScoped()
        {
            var sonIguales = _scoped1.InstanceId == _scoped2.InstanceId;
            return Ok(new
            {
                cicloDeVida = "🔁 SCOPED",
                descripcion = "Una instancia por scope (una por petición HTTP en ASP.NET Core).",
                instancia1 = _scoped1.InstanceId,
                instancia2 = _scoped2.InstanceId,
                sonIguales,
                resultado = sonIguales
                    ? "✅ Misma instancia (comportamiento esperado dentro del mismo scope)"
                    : "❌ Instancias diferentes (inesperado dentro del mismo scope)",
                explicacion = "Dentro de la misma petición HTTP se reutiliza la instancia. Realiza otra petición y verás un ID diferente."
            });
        }

        // ── GET /test/singleton ───────────────────────────────────────────────
        /// <summary>
        /// SINGLETON: Se crea UNA única instancia para toda la vida de la aplicación.
        /// No importa el scope ni cuántas veces se solicite: siempre es el mismo objeto.
        /// Detén y reinicia la app para obtener un ID diferente.
        /// </summary>
        [HttpGet("singleton")]
        public IActionResult GetSingleton()
        {
            var sonIguales = _singleton1.InstanceId == _singleton2.InstanceId;
            return Ok(new
            {
                cicloDeVida = "♾️ SINGLETON",
                descripcion = "Una única instancia para toda la vida de la aplicación.",
                instancia1 = _singleton1.InstanceId,
                instancia2 = _singleton2.InstanceId,
                sonIguales,
                resultado = sonIguales
                    ? "✅ Misma instancia (comportamiento esperado)"
                    : "❌ Instancias diferentes (error grave de configuración)",
                explicacion = "El ID no cambiará en ninguna petición mientras la aplicación esté en ejecución. Reinicia la app para verlo cambiar."
            });
        }

        // ── GET /test/scopes ──────────────────────────────────────────────────
        /// <summary>
        /// SCOPES MANUALES: Crea dos scopes de forma manual para comparar cómo
        /// se comporta cada ciclo de vida al resolver desde scopes independientes.
        ///
        /// - Transient:  IDs distintos en ambos scopes (siempre nuevo).
        /// - Scoped:     IDs distintos entre scopes, pero iguales dentro del mismo scope.
        /// - Singleton:  Mismo ID en ambos scopes (instancia única global).
        /// </summary>
        [HttpGet("scopes")]
        public IActionResult GetScopes()
        {
            Guid transientA, transientB;
            Guid scopedA1, scopedA2, scopedB1, scopedB2;
            Guid singletonA, singletonB;

            // Scope A
            using (var scopeA = _scopeFactory.CreateScope())
            {
                transientA = scopeA.ServiceProvider.GetRequiredService<ITransientService>().InstanceId;
                scopedA1 = scopeA.ServiceProvider.GetRequiredService<IScopedService>().InstanceId;
                scopedA2 = scopeA.ServiceProvider.GetRequiredService<IScopedService>().InstanceId;
                singletonA = scopeA.ServiceProvider.GetRequiredService<ISingletonService>().InstanceId;
            }

            // Scope B (independiente del anterior)
            using (var scopeB = _scopeFactory.CreateScope())
            {
                transientB = scopeB.ServiceProvider.GetRequiredService<ITransientService>().InstanceId;
                scopedB1 = scopeB.ServiceProvider.GetRequiredService<IScopedService>().InstanceId;
                scopedB2 = scopeB.ServiceProvider.GetRequiredService<IScopedService>().InstanceId;
                singletonB = scopeB.ServiceProvider.GetRequiredService<ISingletonService>().InstanceId;
            }

            return Ok(new
            {
                titulo = "🔬 Comparativa de scopes manuales",
                transient = new
                {
                    cicloDeVida = "🔄 TRANSIENT",
                    scopeA = transientA,
                    scopeB = transientB,
                    sonIguales = transientA == transientB,
                    explicacion = "Siempre diferente, independientemente del scope."
                },
                scoped = new
                {
                    cicloDeVida = "🔁 SCOPED",
                    scopeA = new { resolucion1 = scopedA1, resolucion2 = scopedA2, sonIgualesDentroDelScope = scopedA1 == scopedA2 },
                    scopeB = new { resolucion1 = scopedB1, resolucion2 = scopedB2, sonIgualesDentroDelScope = scopedB1 == scopedB2 },
                    scopeAyScopeBSonIguales = scopedA1 == scopedB1,
                    explicacion = "Igual dentro del mismo scope, diferente entre scopes distintos."
                },
                singleton = new
                {
                    cicloDeVida = "♾️ SINGLETON",
                    scopeA = singletonA,
                    scopeB = singletonB,
                    sonIguales = singletonA == singletonB,
                    explicacion = "Siempre la misma instancia global sin importar el scope."
                }
            });
        }

        // ── GET /test/all ─────────────────────────────────────────────────────
        /// <summary>
        /// RESUMEN: Muestra los tres ciclos de vida en una sola petición.
        /// Útil para comparar los IDs y el comportamiento de un vistazo.
        /// </summary>
        [HttpGet("all")]
        public IActionResult GetAll()
        {
            return Ok(new
            {
                titulo = "📚 Resumen de ciclos de vida de DI",
                instrucciones = "Llama a este endpoint varias veces y observa qué IDs cambian y cuáles permanecen.",
                servicios = new[]
                {
                    new
                    {
                        cicloDeVida = "🔄 TRANSIENT",
                        regla = "Nueva instancia en cada resolución.",
                        instancia1 = _transient1.InstanceId,
                        instancia2 = _transient2.InstanceId,
                        instancias1y2SonIguales = _transient1.InstanceId == _transient2.InstanceId,
                        cambiaCadaPeticion = true
                    },
                    new
                    {
                        cicloDeVida = "🔁 SCOPED",
                        regla = "Una instancia por petición HTTP (scope).",
                        instancia1 = _scoped1.InstanceId,
                        instancia2 = _scoped2.InstanceId,
                        instancias1y2SonIguales = _scoped1.InstanceId == _scoped2.InstanceId,
                        cambiaCadaPeticion = true
                    },
                    new
                    {
                        cicloDeVida = "♾️ SINGLETON",
                        regla = "Una instancia única para toda la aplicación.",
                        instancia1 = _singleton1.InstanceId,
                        instancia2 = _singleton2.InstanceId,
                        instancias1y2SonIguales = _singleton1.InstanceId == _singleton2.InstanceId,
                        cambiaCadaPeticion = false
                    }
                }
            });
        }
    }
}

