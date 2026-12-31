using UnityEngine;
using UnityEngine.EventSystems;

namespace Pong
{
    /// <summary>
    /// Selecciona el control al mover el ratón por encima, para que nunca haya uno
    /// resaltado por el ratón y otro por el teclado o el mando. Un ratón quieto no
    /// cambia la selección, aunque aparezca un botón debajo.
    /// </summary>
    public class SeleccionAlPasar : MonoBehaviour, IPointerMoveHandler
    {
        /// <summary>Marca este control como seleccionado si el ratón se ha movido.</summary>
        /// <param name="eventData">Datos del puntero.</param>
        public void OnPointerMove(PointerEventData eventData)
        {
            if (eventData.delta == Vector2.zero || EventSystem.current == null) return;

            EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }
}
