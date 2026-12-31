using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Pong
{
    /// <summary>
    /// Recibe las acciones de partida desde el Player Input del mismo objeto (mapa Gameplay,
    /// Invoke Unity Events) y las convierte en eventos.
    /// </summary>
    public class EntradaPartida : MonoBehaviour
    {
        /// <summary>Se ha pedido sacar.</summary>
        public event Action AlLanzar;

        /// <summary>Se ha pedido volver a jugar.</summary>
        public event Action AlReiniciar;

        /// <summary>Se ha pedido salir de la partida.</summary>
        public event Action AlSalir;

        /// <summary>Acción Lanzar.</summary>
        /// <param name="context">Contexto de la acción.</param>
        public void OnLanzar(InputAction.CallbackContext context)
        {
            if (context.started) AlLanzar?.Invoke();
        }

        /// <summary>Acción Reiniciar.</summary>
        /// <param name="context">Contexto de la acción.</param>
        public void OnReiniciar(InputAction.CallbackContext context)
        {
            if (context.started) AlReiniciar?.Invoke();
        }

        /// <summary>Acción Salir.</summary>
        /// <param name="context">Contexto de la acción.</param>
        public void OnSalir(InputAction.CallbackContext context)
        {
            if (context.started) AlSalir?.Invoke();
        }
    }
}
