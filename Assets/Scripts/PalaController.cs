using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))] // Cinemático, con Interpolate activado
public class PalaController : MonoBehaviour
{
    const float MAX_Y = 4.3f;
    const float MIN_Y = -4.3f;

    [SerializeField] float speed = 15f;

    private float inputY; // Guardamos el valor actual del eje
    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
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

        Vector2 posicion = rb.position;
        posicion.y = Mathf.Clamp(posicion.y + (inputY * speed * Time.fixedDeltaTime), MIN_Y, MAX_Y);
        rb.MovePosition(posicion);
    }
}
