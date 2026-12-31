using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Cuadrado que señala el botón seleccionado del menú y parpadea al elegirlo.
    /// Va en el objeto Cursor, junto a su Image.
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class CursorMenu : MonoBehaviour
    {
        [Header("Posición")]
        [Tooltip("Separación entre el cursor y la primera letra del botón.")]
        [SerializeField] private float margenAdicional = 50f;

        [Header("Parpadeo al elegir")]
        [Tooltip("Veces que parpadea antes de entrar en la partida.")]
        [Min(0)]
        [SerializeField] private int parpadeos = 4;
        [Tooltip("Duración de cada medio parpadeo, en segundos.")]
        [Min(0f)]
        [SerializeField] private float intervaloParpadeo = 0.1f;

        private Image imagen;

        /// <summary>Muestra u oculta el cursor.</summary>
        public bool Visible
        {
            set => Imagen.enabled = value;
        }

        private Image Imagen => imagen != null ? imagen : imagen = GetComponent<Image>();

        /// <summary>Sitúa el cursor a la izquierda de la primera letra del botón.</summary>
        /// <param name="boton">Botón que se señala.</param>
        public void Senalar(GameObject boton)
        {
            if (boton == null) return;

            TextMeshProUGUI texto = boton.GetComponentInChildren<TextMeshProUGUI>();
            if (texto == null) return;

            // La malla debe estar al día para saber dónde empieza la primera letra
            texto.ForceMeshUpdate();
            if (texto.textInfo.characterCount == 0) return;

            float xPrimeraLetra = texto.textInfo.characterInfo[0].origin;
            Vector3 inicio = texto.transform.TransformPoint(new Vector3(xPrimeraLetra, 0f, 0f));
            transform.position = new Vector3(inicio.x - margenAdicional, boton.transform.position.y, boton.transform.position.z);
        }

        /// <summary>Hace parpadear el cursor y lo deja visible.</summary>
        /// <returns>Corrutina que termina con el último parpadeo.</returns>
        public IEnumerator Parpadear()
        {
            for (int i = 0; i < parpadeos; i++)
            {
                Visible = false;
                yield return new WaitForSeconds(intervaloParpadeo);
                Visible = true;
                yield return new WaitForSeconds(intervaloParpadeo);
            }
        }
    }
}
