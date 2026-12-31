using UnityEngine;
using UnityEngine.InputSystem;

namespace Pong
{
    /// <summary>Control de una pala por un jugador: traduce la entrada en movimiento.</summary>
    [RequireComponent(typeof(PalaMotor))]
    public class PalaController : MonoBehaviour
    {
        [Header("Control del jugador")]
        [Tooltip("Velocidad de la pala del jugador, en unidades por segundo.")]
        [Min(0f)]
        [SerializeField] private float speed = 15f;

        private float inputY; // Guardamos el valor actual del eje
        private PalaMotor motor;

        void Awake()
        {
            motor = GetComponent<PalaMotor>();
        }

        /// <summary>Recibe el eje de movimiento (1, -1 o 0) desde Player Input.</summary>
        /// <param name="context">Contexto de la acción de movimiento.</param>
        public void OnMove(InputAction.CallbackContext context)
        {
            // Lee el valor del eje (1, -1 o 0)
            inputY = context.ReadValue<float>();
        }

        void FixedUpdate()
        {
            if (inputY == 0) return;

            motor.Desplazar(inputY * speed * Time.fixedDeltaTime);
        }
    }
}
