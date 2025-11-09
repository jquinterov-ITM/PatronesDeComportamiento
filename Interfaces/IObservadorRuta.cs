namespace PatronesDeComportamiento.Interfaces;

/// <summary>
/// Interfaz que define el contrato para los observadores de rutas.
/// Patrón Observer - Define cómo los observadores reciben notificaciones.
/// Principio: Interface Segregation (I de SOLID)
/// </summary>
public interface IObservadorRuta
{
    /// <summary>
    /// Método llamado cuando el navegador notifica un cambio de ruta.
    /// </summary>
    /// <param name="mensaje">Mensaje con información de la ruta actualizada</param>
    void Actualizar(string mensaje);
}
