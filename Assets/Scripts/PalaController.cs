using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Control de una pala por un jugador: traduce la entrada en movimiento.</summary>
[RequireComponent(typeof(PalaMotor))]
public class PalaController : MonoBehaviour
{
    [Header("Control del jugador")]
    [Tooltip("Velocidad de la pala del jugador, en unidades por segundo.")]
    [SerializeField] private float speed = 15f;

    private float inputY; // Guardamos el valor actual del eje
    private PalaMotor motor;

    /// <summary>Obtiene el motor que mueve la pala.</summary>
    void Awake()
    {
        motor = GetComponent<PalaMotor>();
    }

    /// <summary>Recibe el eje de movimiento (1, -1 o 0) desde Player Input.</summary>
    public void OnMove(InputAction.CallbackContext context)
    {
        // Lee el valor del eje (1, -1 o 0)
        inputY = context.ReadValue<float>();
    }

    /// <summary>Desplaza la pala mientras haya entrada.</summary>
    void FixedUpdate()
    {
        if (inputY == 0) return;

        motor.Desplazar(inputY * speed * Time.fixedDeltaTime);
    }
}
