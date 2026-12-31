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
        [Tooltip("Cierra el juego (Esc o Start).")]
        [SerializeField] private InputActionReference salir;

        /// <summary>Se ha pedido confirmar el botón seleccionado.</summary>
        public event Action AlConfirmar;

        /// <summary>Se ha pedido salir del juego.</summary>
        public event Action AlSalir;

        void OnEnable()
        {
            Activar(confirmar, Confirmar);
            Activar(salir, Salir);
        }

        void OnDisable()
        {
            Desactivar(confirmar, Confirmar);
            Desactivar(salir, Salir);
        }

        private void Confirmar(InputAction.CallbackContext context) => AlConfirmar?.Invoke();

        private void Salir(InputAction.CallbackContext context) => AlSalir?.Invoke();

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
