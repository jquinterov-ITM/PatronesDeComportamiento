using PatronesDeComportamiento.Core;
using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Command;

/// <summary>
/// Comando concreto que encapsula una solicitud de navegación.
/// Principio: Single Responsibility (S de SOLID) - Solo encapsula un comando.
/// Principio: Dependency Inversion (D de SOLID) - Depende de abstracciones.
/// </summary>
public class EjecutarRuta : IComandoRuta
{
    private readonly Navegador _navegador;
    private readonly string _origen;
    private readonly string _destino;

    /// <summary>
    /// Constructor del comando de ejecución de ruta.
    /// </summary>
    /// <param name="navegador">Instancia del navegador (receptor)</param>
    /// <param name="origen">Punto de origen</param>
    /// <param name="destino">Punto de destino</param>
    public EjecutarRuta(Navegador navegador, string origen, string destino)
    {
  _navegador = navegador;
      _origen = origen;
        _destino = destino;
    }

    /// <summary>
    /// Ejecuta el comando de navegación delegando al navegador.
    /// </summary>
    public void Ejecutar()
    {
        _navegador.Navegar(_origen, _destino);
    }
}
