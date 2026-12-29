using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))] // Cinemático, con Interpolate activado
public class MovimientoVertical : MonoBehaviour
{
    [SerializeField] private float velocidad = 2f; // Velocidad del movimiento
    [SerializeField] private float rangoSuperior = 3f; // Límite superior
    [SerializeField] private float rangoInferior = -3f; // Límite inferior
    [SerializeField] private int direccion = 1; // Dirección del movimiento (1 = arriba, -1 = abajo)

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void FixedUpdate()
    {
        // Actualiza la posición del objeto
        rb.MovePosition(rb.position + new Vector2(0, velocidad * direccion * Time.fixedDeltaTime));

        // Cambia la dirección si llega a los límites
        if (rb.position.y > rangoSuperior)
        {
            direccion = -1; // Cambiar a dirección hacia abajo
        }
        else if (rb.position.y < rangoInferior)
        {
            direccion = 1; // Cambiar a dirección hacia arriba
        }
    }
}
