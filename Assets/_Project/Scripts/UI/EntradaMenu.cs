using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Pong
{
    /// <summary>
    /// Entrada propia del menú. La navegación, Enter, el botón inferior del mando y el ratón
    /// los gestiona el EventSystem; aquí solo está lo que este no cubre.
    /// </summary>
    public class EntradaMenu : MonoBehaviour
    {
        [Header("Acciones del mapa Menu de ControlesPong")]
        [Tooltip("Confirma el botón seleccionado además de Submit (Espacio).")]
        [SerializeField] private InputActionReference confirmar;
        [Tooltip("Vuelve atrás y, en la pantalla principal, cierra el juego (Esc o Start).")]
        [SerializeField] private InputActionReference salir;
        [Tooltip("Vuelve a la pantalla anterior (botón derecho del mando).")]
        [SerializeField] private InputActionReference volver;

        /// <summary>Se ha pedido confirmar el botón seleccionado.</summary>
        public event Action AlConfirmar;

        /// <summary>Se ha pedido ir atrás o salir del juego.</summary>
        public event Action AlSalir;

        /// <summary>Se ha pedido volver a la pantalla anterior.</summary>
        public event Action AlVolver;

        void OnEnable()
        {
            Activar(confirmar, Confirmar);
            Activar(salir, Salir);
            Activar(volver, Volver);
        }

        void OnDisable()
        {
            Desactivar(confirmar, Confirmar);
            Desactivar(salir, Salir);
            Desactivar(volver, Volver);
        }

        private void Confirmar(InputAction.CallbackContext context) => AlConfirmar?.Invoke();

        private void Salir(InputAction.CallbackContext context) => AlSalir?.Invoke();

        private void Volver(InputAction.CallbackContext context) => AlVolver?.Invoke();

        private void Activar(InputActionReference referencia, Action<InputAction.CallbackContext> respuesta)
        {
            if (referencia == null)
            {
                Debug.LogError("Falta asignar una acción en EntradaMenu.", this);
                return;
            }

            referencia.action.performed += respuesta;
            referencia.action.Enable();
        }

        private static void Desactivar(InputActionReference referencia, Action<InputAction.CallbackContext> respuesta)
        {
            if (referencia == null) return;

            referencia.action.performed -= respuesta;
            referencia.action.Disable();
        }
    }
}
