namespace PatronesDeComportamiento.Interfaces;

/// <summary>
/// Interfaz que define el contrato para las estrategias de cálculo de rutas.
/// Patrón Strategy - Define la familia de algoritmos intercambiables.
/// Principio: Interface Segregation (I de SOLID)
/// </summary>
public interface IModoRuta
{
    /// <summary>
    /// Calcula una ruta entre dos puntos según el algoritmo específico.
    /// </summary>
    /// <param name="origen">Punto de origen de la ruta</param>
    /// <param name="destino">Punto de destino de la ruta</param>
    /// <returns>Descripción textual de la ruta calculada</returns>
    string CalcularRuta(string origen, string destino);
}
