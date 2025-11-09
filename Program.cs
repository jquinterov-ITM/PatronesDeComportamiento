using System.Text;
using PatronesDeComportamiento.Command;
using PatronesDeComportamiento.Core;
using PatronesDeComportamiento.Interfaces;
using PatronesDeComportamiento.Observer;
using PatronesDeComportamiento.Strategy;

namespace PatronesDeComportamiento;

/// <summary>
/// Sistema de Navegación GPS - Demostración de Patrones de Diseño y Principios SOLID
/// 
/// Patrones Implementados:
/// - Strategy Pattern: Para algoritmos de cálculo de rutas intercambiables
/// - Observer Pattern: Para notificar cambios a múltiples componentes
/// - Command Pattern: Para encapsular solicitudes como objetos
/// 
/// Principios SOLID:
/// - S: Single Responsibility - Cada clase tiene una única responsabilidad
/// - O: Open/Closed - Abierto a extensión, cerrado a modificación
/// - L: Liskov Substitution - Las implementaciones son intercambiables
/// - I: Interface Segregation - Interfaces específicas y cohesivas
/// - D: Dependency Inversion - Depende de abstracciones, no de concreciones
/// 
/// Autores: JUDIE STEPHANY ACEVEDO PINEDA, CARLOS MOSQUERA COPETE, JORGE FELIX BANGUERA VILLALOBO, JHONATAN QUINTERO VARELA
/// Institución: Instituto Tecnológico Metropolitano - ITM
/// Año: 2025
/// </summary>
class Program
{
    static void Main(string[] args)
    {
        // Configurar codificación UTF-8 para mostrar emojis correctamente
        Console.OutputEncoding = Encoding.UTF8;

        MostrarEncabezado();

        // Configuración inicial del sistema
        var navegador = new Navegador();
        var invocador = new Invocador();

        Console.WriteLine("\n📋 CONFIGURACIÓN INICIAL:\n");

        // Agregar observadores (Observer Pattern)
        navegador.AgregarObservador(new VistaUsuario("Móvil"));
        navegador.AgregarObservador(new SistemaAudio(70, "Español"));

        Console.WriteLine("\n" + new string('═', 60));

        // ESCENARIO 1: Ruta Más Rápida
        EjecutarEscenario(
            navegador,
            invocador,
            1,
            "Usando Ruta Más Rápida",
            new RutaMasRapida(),
            "Medellín Centro",
            "Aeropuerto José María Córdova"
        );

        // ESCENARIO 2: Cambio dinámico a Ruta Más Corta
        EjecutarEscenario(
            navegador,
            invocador,
            2,
            "Cambio Dinámico a Ruta Más Corta",
            new RutaMasCorta(),
            "Envigado",
            "Sabaneta"
        );

        // ESCENARIO 3: Ruta Sin Peajes
        EjecutarEscenario(
            navegador,
            invocador,
            3,
            "Ruta Sin Peajes (Economía)",
            new RutaSinPeajes(),
            "Bello",
            "Itagüí"
        );

        // ESCENARIO 4: Agregar observador dinámicamente
        Console.WriteLine("\n╔" + new string('═', 58) + "╗");
        Console.WriteLine("║ ESCENARIO 4: Agregar Observador Dinámicamente           ║");
        Console.WriteLine("╚" + new string('═', 58) + "╝\n");

        IObservadorRuta vistaTablet = new VistaUsuario("Tablet");
        navegador.AgregarObservador(vistaTablet);

        navegador.SetModoRuta(new RutaMasRapida());
        IComandoRuta comando4 = new EjecutarRuta(navegador, "Rionegro", "La Ceja");
        invocador.EstablecerComando(comando4);
        invocador.EjecutarComando();

        Console.WriteLine(new string('═', 60));

        // Resumen final
        MostrarResumen();

        Console.WriteLine("\n✅ Demostración completada exitosamente.");
        Console.WriteLine("   Presiona cualquier tecla para salir...");
        Console.ReadKey();
    }

    /// <summary>
    /// Ejecuta un escenario de prueba completo.
    /// </summary>
    private static void EjecutarEscenario(
        Navegador navegador,
        Invocador invocador,
        int numeroEscenario,
        string descripcion,
        IModoRuta estrategia,
        string origen,
        string destino)
    {
        Console.WriteLine($"\n╔{new string('═', 57)}╗");
        Console.WriteLine($"║          ESCENARIO {numeroEscenario}: {descripcion,-33}║");
        Console.WriteLine($"╚{new string('═', 57)}╝\n");

        // Establecer estrategia (Strategy Pattern)
        navegador.SetModoRuta(estrategia);

        // Crear y ejecutar comando (Command Pattern)
        IComandoRuta comando = new EjecutarRuta(navegador, origen, destino);
        invocador.EstablecerComando(comando);
        invocador.EjecutarComando();

        Console.WriteLine(new string('═', 60));
    }

    /// <summary>
    /// Muestra el encabezado del sistema.
    /// </summary>
    private static void MostrarEncabezado()
    {
        Console.Clear();
        Console.WriteLine("╔" + new string('═', 58) + "╗");
        Console.WriteLine("║    SISTEMA DE NAVEGACIÓN GPS - PATRONES DE DISEÑO        ║");
        Console.WriteLine("║            Strategy + Observer + Command                 ║");
        Console.WriteLine("║                                                          ║");
        Console.WriteLine("║     Instituto Tecnológico Metropolitano - ITM            ║");
        Console.WriteLine("║        Medellín, Antioquia, Colombia - 2025              ║");
        Console.WriteLine("╚" + new string('═', 58) + "╝");
    }

    /// <summary>
    /// Muestra el resumen de patrones y principios aplicados.
    /// </summary>
    private static void MostrarResumen()
    {
        Console.WriteLine("\n╔" + new string('═', 58) + "╗");
        Console.WriteLine("║            RESUMEN DE PATRONES APLICADOS                 ║");
        Console.WriteLine("╚" + new string('═', 58) + "╝\n");

        Console.WriteLine("✅ PATRONES DE COMPORTAMIENTO IMPLEMENTADOS:\n");
        Console.WriteLine("   🎨 Strategy Pattern (Patrón Estrategia)");
        Console.WriteLine("      → Algoritmos de rutas intercambiables");
        Console.WriteLine("      → Permite cambiar estrategias en tiempo de ejecución");
        Console.WriteLine("      → Implementado en: RutaMasRapida, RutaMasCorta, RutaSinPeajes\n");

        Console.WriteLine("   👀 Observer Pattern (Patrón Observador)");
        Console.WriteLine("      → Notificación automática a múltiples componentes");
        Console.WriteLine("      → Desacopla el emisor de los receptores");
        Console.WriteLine("      → Implementado en: VistaUsuario, SistemaAudio\n");

        Console.WriteLine("   ⚡ Command Pattern (Patrón Comando)");
        Console.WriteLine("      → Encapsulación de solicitudes como objetos");
        Console.WriteLine("      → Separa la solicitud de su ejecución");
        Console.WriteLine("      → Implementado en: EjecutarRuta, Invocador\n");

        Console.WriteLine(new string('═', 60) + "\n");

        Console.WriteLine("✅ PRINCIPIOS SOLID APLICADOS:\n");
        Console.WriteLine("   S - Single Responsibility Principle (Responsabilidad Única)");
        Console.WriteLine("       → Cada clase tiene una única responsabilidad bien definida");
        Console.WriteLine("       → Ejemplo: RutaMasCorta solo calcula rutas cortas\n");

        Console.WriteLine("   O - Open/Closed Principle (Abierto/Cerrado)");
        Console.WriteLine("       → Abierto a extensión, cerrado a modificación");
        Console.WriteLine("       → Ejemplo: Agregar nueva estrategia sin modificar código existente\n");

        Console.WriteLine("   L - Liskov Substitution Principle (Sustitución de Liskov)");
        Console.WriteLine("       → Las estrategias son completamente intercambiables");
        Console.WriteLine("       → Ejemplo: Cualquier IModoRuta puede sustituir a otra\n");

        Console.WriteLine("   I - Interface Segregation Principle (Segregación de Interfaces)");
        Console.WriteLine("       → Interfaces específicas y cohesivas");
        Console.WriteLine("       → Ejemplo: IModoRuta, IObservadorRuta, IComandoRuta\n");

        Console.WriteLine("   D - Dependency Inversion Principle (Inversión de Dependencias)");
        Console.WriteLine("       → Dependencia de abstracciones, no de concreciones");
        Console.WriteLine("       → Ejemplo: Navegador depende de IModoRuta, no de RutaMasRapida\n");

        Console.WriteLine(new string('═', 60));
    }
}
