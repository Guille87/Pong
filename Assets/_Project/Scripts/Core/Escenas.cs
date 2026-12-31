using UnityEngine.SceneManagement;

namespace Pong
{
    /// <summary>
    /// Único sitio con los nombres de las escenas y su carga.
    /// </summary>
    public static class Escenas
    {
        private const string Menu = "MenuPrincipal";
        private const string Partida = "MainScene";

        /// <summary>Carga el menú principal.</summary>
        public static void CargarMenu() => SceneManager.LoadScene(Menu);

        /// <summary>Carga la partida con el modo guardado en GameSettings.</summary>
        public static void CargarPartida() => SceneManager.LoadScene(Partida);
    }
}
