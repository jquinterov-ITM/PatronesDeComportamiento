using PatronesDeComportamiento.Interfaces;

namespace PatronesDeComportamiento.Command;

/// <summary>
/// Invocador que ejecuta comandos sin conocer su lógica interna.
/// Principio: Single Responsibility (S de SOLID) - Solo ejecuta comandos.
/// Principio: Dependency Inversion (D de SOLID) - Depende de IComandoRuta (abstracción).
/// </summary>
public class Invocador
{
    private IComandoRuta? _comando;

    /// <summary>
    /// Establece el comando que será ejecutado.
    /// </summary>
    /// <param name="comando">Comando a ejecutar</param>
    public void EstablecerComando(IComandoRuta comando)
    {
        _comando = comando;
    }

    /// <summary>
    /// Ejecuta el comando previamente establecido.
    /// </summary>
    public void EjecutarComando()
    {
        if (_comando == null)
        {
      Console.WriteLine("?? No hay comando establecido.");
         return;
        }

   _comando.Ejecutar();
  }
}
