using UnityEngine;
using UnityEngine.SceneManagement;

namespace Pong
{
    /// <summary>
    /// Único sitio con los nombres de las escenas, su carga y el cierre del juego.
    /// </summary>
    public static class Escenas
    {
        private const string Menu = "MenuPrincipal";
        private const string Partida = "MainScene";

        /// <summary>Carga el menú principal.</summary>
        public static void CargarMenu() => SceneManager.LoadScene(Menu);

        /// <summary>Carga la partida con el modo guardado en GameSettings.</summary>
        public static void CargarPartida() => SceneManager.LoadScene(Partida);

        /// <summary>Cierra el juego. En el editor detiene el modo Play.</summary>
        public static void SalirDelJuego()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
