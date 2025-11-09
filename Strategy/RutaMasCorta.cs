using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Strategy;

/// <summary>
/// Estrategia concreta que calcula la ruta más corta en distancia.
/// Principio: Single Responsibility (S de SOLID) - Solo calcula rutas cortas.
/// Principio: Open/Closed (O de SOLID) - Extensible sin modificar navegador.
/// </summary>
public class RutaMasCorta : IModoRuta
{
    /// <summary>
    /// Calcula la ruta con menor distancia entre origen y destino.
    /// </summary>
    public string CalcularRuta(string origen, string destino)
    {
        return $"?? Ruta más CORTA de {origen} a {destino}: 12.5 km - 25 min (vía directa)";
    }
}
