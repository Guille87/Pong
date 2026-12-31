using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Botón del menú que representa un modo de juego. Escribe su nombre y ajusta
    /// el área clicable al ancho del texto.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class BotonModo : MonoBehaviour
    {
        [Tooltip("Modo de juego que se carga al pulsar este botón.")]
        [SerializeField] private ModoJuego modo;

        [Tooltip("Ancho clicable que se añade al del texto, contando el hueco del cursor.")]
        [Min(0f)]
        [SerializeField] private float margenClic = 120f;

        /// <summary>Modo de juego de este botón.</summary>
        public ModoJuego Modo => modo;

        void Awake()
        {
            TextMeshProUGUI texto = GetComponentInChildren<TextMeshProUGUI>();
            if (modo == null || texto == null) return;

            texto.text = modo.Nombre;
            Vector2 medida = texto.rectTransform.sizeDelta;
            medida.x = Mathf.Ceil(texto.preferredWidth) + margenClic;
            texto.rectTransform.sizeDelta = medida;
        }
    }
}
