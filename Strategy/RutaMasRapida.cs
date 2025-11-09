using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Strategy;

/// <summary>
/// Estrategia concreta que calcula la ruta más rápida en tiempo.
/// Principio: Single Responsibility (S de SOLID) - Solo calcula rutas rápidas.
/// Principio: Liskov Substitution (L de SOLID) - Intercambiable con otras estrategias.
/// </summary>
public class RutaMasRapida : IModoRuta
{
    /// <summary>
    /// Calcula la ruta con menor tiempo de viaje entre origen y destino.
    /// </summary>
    public string CalcularRuta(string origen, string destino)
    {
        return $"? Ruta más RÁPIDA de {origen} a {destino}: 18.2 km - 18 min (vía autopista)";
    }
}
