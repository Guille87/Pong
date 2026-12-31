using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Una pantalla del menú (principal, modos...). Aparece con un fundido y sabe
    /// qué botón debe quedar seleccionado.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class PantallaMenu : MonoBehaviour
    {
        [Header("Selección")]
        [Tooltip("Botón que queda seleccionado al abrir la pantalla por primera vez.")]
        [SerializeField] private Selectable primerBoton;

        [Header("Transición")]
        [Tooltip("Duración del fundido de entrada, en segundos.")]
        [Min(0f)]
        [SerializeField] private float duracionFundido = 0.15f;

        /// <summary>Botón que queda seleccionado al abrir la pantalla.</summary>
        public Selectable PrimerBoton => primerBoton;

        /// <summary>Activa la pantalla y la hace aparecer poco a poco.</summary>
        public void Mostrar()
        {
            gameObject.SetActive(true);
            StartCoroutine(Aparecer());
        }

        /// <summary>Oculta la pantalla.</summary>
        public void Ocultar() => gameObject.SetActive(false);

        private IEnumerator Aparecer()
        {
            CanvasGroup grupo = GetComponent<CanvasGroup>();

            for (float t = 0f; t < duracionFundido; t += Time.unscaledDeltaTime)
            {
                grupo.alpha = t / duracionFundido;
                yield return null;
            }

            grupo.alpha = 1f;
        }
    }
}
