using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Strategy;

/// <summary>
/// Estrategia concreta que calcula rutas evitando peajes.
/// Principio: Single Responsibility (S de SOLID) - Solo calcula rutas sin peajes.
/// Principio: Liskov Substitution (L de SOLID) - Funciona como cualquier IModoRuta.
/// </summary>
public class RutaSinPeajes : IModoRuta
{
    /// <summary>
    /// Calcula una ruta que evita todas las carreteras con peajes.
    /// </summary>
    public string CalcularRuta(string origen, string destino)
    {
        return $"?? Ruta SIN PEAJES de {origen} a {destino}: 15.8 km - 28 min (vías alternas)";
    }
}
