using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Fila de opciones con varios valores. Se cambia con izquierda y derecha, con
    /// Enter o el botón inferior del mando, o haciendo clic en una mitad de la fila.
    /// </summary>
    public class SelectorOpcion : Selectable, IPointerClickHandler, ISubmitHandler
    {
        [Header("Selector")]
        [Tooltip("Texto donde se escribe el valor elegido.")]
        [SerializeField] private TMP_Text valor;

        private string[] opciones = new string[0];

        /// <summary>Posición de la opción elegida.</summary>
        public int Indice { get; private set; }

        /// <summary>Se ha elegido otra opción.</summary>
        public event Action<int> AlCambiar;

        /// <summary>Establece las opciones posibles sin avisar de ningún cambio.</summary>
        /// <param name="nuevas">Textos de las opciones.</param>
        /// <param name="indice">Opción que queda elegida.</param>
        public void Preparar(string[] nuevas, int indice)
        {
            opciones = nuevas;
            Indice = Mathf.Clamp(indice, 0, Mathf.Max(0, opciones.Length - 1));
            Escribir();
        }

        /// <summary>Pasa a la opción anterior o siguiente, dando la vuelta en los extremos.</summary>
        /// <param name="paso">-1 para la anterior, 1 para la siguiente.</param>
        public void Cambiar(int paso)
        {
            if (opciones.Length < 2) return;

            Indice = (Indice + paso + opciones.Length) % opciones.Length;
            Escribir();
            AlCambiar?.Invoke(Indice);
        }

        /// <summary>Izquierda y derecha cambian el valor; arriba y abajo navegan.</summary>
        /// <param name="eventData">Dirección pulsada.</param>
        public override void OnMove(AxisEventData eventData)
        {
            if (eventData.moveDir == MoveDirection.Left) Cambiar(-1);
            else if (eventData.moveDir == MoveDirection.Right) Cambiar(1);
            else base.OnMove(eventData);
        }

        /// <summary>Con clic: la mitad izquierda retrocede y la derecha avanza.</summary>
        /// <param name="eventData">Datos del puntero.</param>
        public void OnPointerClick(PointerEventData eventData)
        {
            var fila = (RectTransform)transform;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(fila, eventData.position, eventData.pressEventCamera, out Vector2 punto);
            Cambiar(punto.x < fila.rect.center.x ? -1 : 1);
        }

        /// <summary>Enter o el botón inferior pasan a la siguiente.</summary>
        /// <param name="eventData">Datos del evento.</param>
        public void OnSubmit(BaseEventData eventData) => Cambiar(1);

        private void Escribir()
        {
            if (valor != null && opciones.Length > 0) valor.text = "‹  " + opciones[Indice] + "  ›";
        }
    }
}
