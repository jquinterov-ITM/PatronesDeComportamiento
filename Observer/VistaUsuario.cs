using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Observer;

/// <summary>
/// Observador concreto que representa la interfaz visual del usuario.
/// Principio: Single Responsibility (S de SOLID) - Solo muestra información en pantalla.
/// Principio: Open/Closed (O de SOLID) - Se puede agregar sin modificar Navegador.
/// </summary>
public class VistaUsuario : IObservadorRuta
{
    private readonly string _tipoDispositivo;

    /// <summary>
    /// Constructor de la vista de usuario.
    /// </summary>
    /// <param name="tipoDispositivo">Tipo de dispositivo (Móvil, Tablet, Desktop, etc.)</param>
    public VistaUsuario(string tipoDispositivo)
    {
        _tipoDispositivo = tipoDispositivo;
    }

    /// <summary>
    /// Actualiza la interfaz visual cuando el navegador notifica un cambio.
    /// </summary>
    public void Actualizar(string mensaje)
    {
        Console.WriteLine($"?? [VISTA {_tipoDispositivo}] Mostrando en pantalla: {mensaje}");
    }
}
