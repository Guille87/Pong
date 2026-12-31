using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Mueve la pala en vertical dentro de los límites del campo. No decide hacia dónde:
    /// eso lo hacen PalaController (jugador) e CPUController (la máquina).
    /// Va en Pala_Base junto a un Rigidbody2D cinemático con Interpolate.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PalaMotor : MonoBehaviour
    {
        [Header("Límites del campo")]
        [Tooltip("Altura mínima del centro de la pala.")]
        [SerializeField] private float limiteInferior = -4.3f;
        [Tooltip("Altura máxima del centro de la pala.")]
        [SerializeField] private float limiteSuperior = 4.3f;

        private Rigidbody2D rb;

        /// <summary>Altura actual de la pala según la física.</summary>
        public float PosicionY => rb.position.y;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        /// <summary>Ajusta una altura a lo que la pala puede alcanzar.</summary>
        /// <param name="altura">Altura deseada.</param>
        public float Limitar(float altura) => Mathf.Clamp(altura, limiteInferior, limiteSuperior);

        /// <summary>Avanza la distancia indicada (con signo). Llamar desde FixedUpdate.</summary>
        /// <param name="distancia">Unidades a recorrer: positivo sube, negativo baja.</param>
        public void Desplazar(float distancia)
        {
            Vector2 posicion = rb.position;
            posicion.y = Limitar(posicion.y + distancia);
            rb.MovePosition(posicion);
        }

        /// <summary>Coloca la pala de golpe, sin interpolar. Sirve aunque la pala esté desactivada.</summary>
        /// <param name="posicion">Posición del mundo donde queda la pala.</param>
        public void Colocar(Vector3 posicion)
        {
            GetComponent<Rigidbody2D>().position = posicion;
            transform.position = posicion;
        }
    }
}
