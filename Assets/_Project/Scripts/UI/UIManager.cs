using TMPro;
using UnityEngine;

namespace Pong
{
    /// <summary>Muestra el marcador y los mensajes de la partida.</summary>
    public class UIManager : MonoBehaviour
    {
        [Header("Score UI")]
        [Tooltip("Marcador del lado izquierdo.")]
        [SerializeField] private TextMeshProUGUI tmpScoreP1;
        [Tooltip("Marcador del lado derecho.")]
        [SerializeField] private TextMeshProUGUI tmpScoreP2;

        [Header("Status UI")]
        [Tooltip("Texto que anuncia el ganador.")]
        [SerializeField] private TextMeshProUGUI tmpWinText;
        [Tooltip("Texto con la instrucción para volver a jugar.")]
        [SerializeField] private TextMeshProUGUI tmpRestartText;
        [Tooltip("Texto con la instrucción para sacar.")]
        [SerializeField] private TextMeshProUGUI tmpStartText;

        /// <summary>Escribe los puntos de cada lado.</summary>
        /// <param name="p1">Puntos de la izquierda.</param>
        /// <param name="p2">Puntos de la derecha.</param>
        public void ActualizarPuntuacion(int p1, int p2)
        {
            tmpScoreP1.text = p1.ToString();
            tmpScoreP2.text = p2.ToString();
        }

        /// <summary>Muestra u oculta la instrucción de saque.</summary>
        /// <param name="visible">True para mostrarla.</param>
        public void ToggleStartText(bool visible)
        {
            tmpStartText.gameObject.SetActive(visible);
        }

        /// <summary>Anuncia el ganador, en plural si se juega por equipos.</summary>
        /// <param name="ganador">Lado que ha ganado.</param>
        public void MostrarMensajeVictoria(Lado ganador)
        {
            tmpWinText.gameObject.SetActive(true);
            tmpRestartText.gameObject.SetActive(true);

            bool esModoEquipos = GameSettings.Modo != null && GameSettings.Modo.EsPorEquipos;

            if (ganador == Lado.Izquierdo)
            {
                tmpWinText.text = esModoEquipos ? "JUGADOR 1 Y 3 GANAN" : "JUGADOR 1 GANA";
            }
            else
            {
                tmpWinText.text = esModoEquipos ? "JUGADOR 2 Y 4 GANAN" : "JUGADOR 2 GANA";
            }

            tmpRestartText.text = "PRESIONA 'R' O 'Y' PARA VOLVER A JUGAR";
        }

        /// <summary>Oculta todos los mensajes.</summary>
        public void OcultarMensajes()
        {
            tmpWinText.gameObject.SetActive(false);
            tmpRestartText.gameObject.SetActive(false);
            tmpStartText.gameObject.SetActive(false);
        }
    }
}
