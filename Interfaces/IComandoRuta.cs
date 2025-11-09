namespace PatronesDeComportamiento.Interfaces;

/// <summary>
/// Interfaz que define el contrato para los comandos de navegación.
/// Patrón Command - Encapsula una solicitud como un objeto.
/// Principio: Interface Segregation (I de SOLID)
/// </summary>
public interface IComandoRuta
{
    /// <summary>
    /// Ejecuta el comando de navegación.
    /// </summary>
    void Ejecutar();
}
