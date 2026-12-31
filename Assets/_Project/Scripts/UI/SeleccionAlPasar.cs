using UnityEngine;
using UnityEngine.EventSystems;

namespace Pong
{
    /// <summary>
    /// Selecciona el botón al pasar el ratón por encima, para que nunca haya
    /// un botón resaltado por el ratón y otro por el teclado o el mando.
    /// </summary>
    public class SeleccionAlPasar : MonoBehaviour, IPointerEnterHandler
    {
        /// <summary>Marca este botón como seleccionado.</summary>
        /// <param name="eventData">Datos del puntero.</param>
        public void OnPointerEnter(PointerEventData eventData)
        {
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }
}
