using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Control de una pala por un jugador: traduce la entrada en movimiento.</summary>
[RequireComponent(typeof(PalaMotor))]
public class PalaController : MonoBehaviour
{
    [SerializeField] private float speed = 15f;

    private float inputY; // Guardamos el valor actual del eje
    private PalaMotor motor;

    void Awake()
    {
        motor = GetComponent<PalaMotor>();
    }

    // Referencia a la acción de movimiento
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
