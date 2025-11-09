using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Core;

/// <summary>
/// Clase principal que coordina la navegación GPS.
/// Actúa como Contexto en Strategy Pattern y Subject en Observer Pattern.
/// Principio: Single Responsibility (S de SOLID) - Solo coordina navegación.
/// Principio: Dependency Inversion (D de SOLID) - Depende de abstracciones.
/// </summary>
public class Navegador
{
    private IModoRuta? _modoRuta;
    private readonly List<IObservadorRuta> _observadores;

    /// <summary>
    /// Constructor del navegador.
    /// </summary>
    public Navegador()
    {
        _observadores = new List<IObservadorRuta>();
    }

    /// <summary>
    /// Establece la estrategia de cálculo de ruta (Strategy Pattern).
    /// </summary>
    /// <param name="modoRuta">Estrategia de ruta a utilizar</param>
    public void SetModoRuta(IModoRuta modoRuta)
    {
        _modoRuta = modoRuta;
        Console.WriteLine($"✓ Modo de ruta establecido: {modoRuta.GetType().Name}");
    }

    /// <summary>
    /// Agrega un observador a la lista de notificación (Observer Pattern).
    /// </summary>
    /// <param name="observador">Observador a agregar</param>
    public void AgregarObservador(IObservadorRuta observador)
    {
        _observadores.Add(observador);
        Console.WriteLine($"✓ Observador agregado: {observador.GetType().Name}");
    }

    /// <summary>
    /// Elimina un observador de la lista de notificación.
    /// </summary>
    /// <param name="observador">Observador a eliminar</param>
    public void EliminarObservador(IObservadorRuta observador)
    {
        _observadores.Remove(observador);
        Console.WriteLine($"✓ Observador eliminado: {observador.GetType().Name}");
    }

    /// <summary>
    /// Calcula y navega por una ruta, notificando a todos los observadores.
    /// </summary>
    /// <param name="origen">Punto de origen</param>
    /// <param name="destino">Punto de destino</param>
    public void Navegar(string origen, string destino)
    {
        if (_modoRuta == null)
        {
            Console.WriteLine("⚠️ No se ha establecido un modo de ruta.");
            return;
        }

        // Calcula la ruta usando la estrategia actual
        string rutaCalculada = _modoRuta.CalcularRuta(origen, destino);

        // Notifica a todos los observadores
        NotificarObservadores(rutaCalculada);
    }

    /// <summary>
    /// Notifica a todos los observadores registrados.
    /// </summary>
    /// <param name="mensaje">Mensaje a enviar a los observadores</param>
    private void NotificarObservadores(string mensaje)
    {
        Console.WriteLine("\n📡 Notificando a observadores...");
        foreach (var observador in _observadores)
        {
            observador.Actualizar(mensaje);
        }
        Console.WriteLine();
    }
}
