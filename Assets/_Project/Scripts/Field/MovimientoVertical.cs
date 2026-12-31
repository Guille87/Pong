using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Obstáculo que sube y baja entre dos alturas.
    /// Necesita un Rigidbody2D cinemático con Interpolate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))] // Cinemático, con Interpolate activado
    public class MovimientoVertical : MonoBehaviour
    {
        [Header("Movimiento")]
        [Tooltip("Velocidad del obstáculo, en unidades por segundo.")]
        [Min(0f)]
        [SerializeField] private float velocidad = 2f;
        [Tooltip("Altura a partir de la cual empieza a bajar.")]
        [SerializeField] private float rangoSuperior = 3f;
        [Tooltip("Altura a partir de la cual empieza a subir.")]
        [SerializeField] private float rangoInferior = -3f;
        [Tooltip("Sentido inicial: 1 sube, -1 baja.")]
        [SerializeField] private int direccion = 1;

        private Rigidbody2D rb;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        /// <summary>Avanza y cambia de sentido al llegar a un límite.</summary>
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
}
