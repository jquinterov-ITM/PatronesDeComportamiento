using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Observer;

/// <summary>
/// Observador concreto que reproduce instrucciones de voz.
/// Principio: Single Responsibility (S de SOLID) - Solo gestiona audio/voz.
/// Principio: Open/Closed (O de SOLID) - Extensible sin modificar el sistema.
/// </summary>
public class SistemaAudio : IObservadorRuta
{
    private readonly int _volumen;
    private readonly string _idioma;

    /// <summary>
    /// Constructor del sistema de audio.
    /// </summary>
    /// <param name="volumen">Nivel de volumen (0-100)</param>
    /// <param name="idioma">Idioma de las instrucciones de voz</param>
    public SistemaAudio(int volumen, string idioma)
    {
        _volumen = volumen;
    _idioma = idioma;
    }

    /// <summary>
    /// Reproduce instrucciones de voz cuando el navegador notifica un cambio.
    /// </summary>
    public void Actualizar(string mensaje)
    {
   Console.WriteLine($"?? [AUDIO] Reproduciendo en {_idioma} (Vol: {_volumen}%): \"{mensaje}\"");
    }
}
