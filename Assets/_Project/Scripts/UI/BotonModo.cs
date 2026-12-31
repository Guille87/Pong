using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Botón del menú que representa un modo de juego y escribe su nombre.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class BotonModo : MonoBehaviour
    {
        [Tooltip("Modo de juego que se carga al pulsar este botón.")]
        [SerializeField] private ModoJuego modo;

        /// <summary>Modo de juego de este botón.</summary>
        public ModoJuego Modo => modo;

        void Awake()
        {
            TextMeshProUGUI texto = GetComponentInChildren<TextMeshProUGUI>();
            if (modo == null || texto == null) return;

            texto.text = modo.Nombre;
        }
    }
}
