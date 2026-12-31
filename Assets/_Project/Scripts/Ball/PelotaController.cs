using System.Collections;
using UnityEngine;

namespace Pong
{
    /// <summary>Saque, rebotes y velocidad de la pelota, con su sonido y sacudida.</summary>
    public class PelotaController : MonoBehaviour
    {
        [Header("Audio")]
        [Tooltip("Sonido al golpear una pala.")]
        [SerializeField] private AudioClip sfxPaddle;
        [Tooltip("Sonido al rebotar en paredes y obstáculos.")]
        [SerializeField] private AudioClip sfxWall;
        [Tooltip("Sonido al entrar en una portería.")]
        [SerializeField] private AudioClip sfxFail;

        [Header("Física")]
        [Tooltip("Rapidez de la pelota al sacar, en unidades por segundo.")]
        [Min(0f)]
        [SerializeField] private float fuerzaInicial = 10f;
        [Tooltip("Factor por el que se multiplica la rapidez en cada golpe de pala.")]
        [Min(0f)]
        [SerializeField] private float multiplicadorVelocidad = 1.05f;
        [Tooltip("Tope de rapidez, para evitar errores de física.")]
        [Min(0f)]
        [SerializeField] private float velocidadMaxima = 25f;
        [Tooltip("Espera antes del saque, en segundos.")]
        [Min(0f)]
        [SerializeField] private float delayLanzamiento = 1f;

        Rigidbody2D rb;
        private Coroutine corrutinaLanzamiento;
        private CameraShake camShake;
        // Los cuerpos cinemáticos en movimiento alteran el rebote; la rapidez la fija el juego
        private float rapidez;

        private const float MIN_ANG = 25f;
        private const float MAX_ANG = 40f;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();

            if (Camera.main != null)
            {
                camShake = Camera.main.GetComponent<CameraShake>();
            }
        }

        /// <summary>Aparece quieta en el centro.</summary>
        void OnEnable()
        {
            rb.linearVelocity = Vector2.zero;
            rb.position = Vector2.zero;
            transform.position = Vector2.zero;
        }

        /// <summary>Saca desde el centro hacia un lado: 1 derecha, -1 izquierda.</summary>
        /// <param name="direccionX">1 hacia la derecha, -1 hacia la izquierda.</param>
        public void LanzarDesdeCentro(int direccionX)
        {
            // Si ya había una corrutina en marcha, la cancelamos para evitar duplicar velocidad
            if (corrutinaLanzamiento != null) StopCoroutine(corrutinaLanzamiento);

            rb.linearVelocity = Vector2.zero;
            rb.position = Vector2.zero;
            transform.position = Vector2.zero;
            corrutinaLanzamiento = StartCoroutine(LanzarPelota(direccionX));
        }

        /// <summary>Espera y lanza con un ángulo al azar.</summary>
        private IEnumerator LanzarPelota(int direccionX)
        {
            yield return new WaitForSeconds(delayLanzamiento);

            float angulo = Random.Range(MIN_ANG, MAX_ANG) * Mathf.Deg2Rad;
            int direccionY = Random.value > 0.5f ? 1 : -1;

            Vector2 direccionVector = new Vector2(Mathf.Cos(angulo) * direccionX, Mathf.Sin(angulo) * direccionY);

            rapidez = fuerzaInicial;
            rb.linearVelocity = direccionVector * rapidez;
            corrutinaLanzamiento = null;
        }

        /// <summary>Reacciona a cada rebote según lo golpeado.</summary>
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Pala")) // Tag genérico para todas las palas
            {
                AudioManager.Instance.PlaySound(sfxPaddle, 0.2f);
                IncrementarVelocidad();
                CorregirAnguloVertical();
            }
            else if (collision.gameObject.CompareTag("Circulos"))
            {
                AudioManager.Instance.PlaySound(sfxWall, 0.2f);
                MantenerRapidez();
                CorregirAnguloVertical();
                // Sacudida
                if (camShake != null) camShake.Shake(0.12f, 0.07f);
            }
            else
            {
                AudioManager.Instance.PlaySound(sfxWall, 0.2f);
                MantenerRapidez();
            }
        }

        /// <summary>Evita trayectorias casi verticales u horizontales sin cambiar la rapidez.</summary>
        private void CorregirAnguloVertical()
        {
            Vector2 vel = rb.linearVelocity;
            float magnitudActual = vel.magnitude;

            bool necesitaAjuste = false;

            // Si el movimiento horizontal (X) es muy pequeño comparado con el vertical (Y)
            // significa que la pelota está rebotando casi verticalmente.
            if (Mathf.Abs(vel.x) < 3f) 
            {
                // Le damos un impulso mínimo en X para que avance hacia un lado
                // Si vel.x es casi 0, usamos la posición para saber si mandarla a la derecha o izquierda
                float direccionX = (vel.x >= 0) ? 5f : -5f;
                vel.x = direccionX;
                necesitaAjuste = true;
            }

            if (Mathf.Abs(vel.y) < 0.5f)
            {
                // Le damos un pequeño empujón hacia arriba o abajo aleatoriamente
                float nuevaY = (Random.value > 0.5f) ? 1.5f : -1.5f;
                vel.y = nuevaY;
                necesitaAjuste = true;
            }

            if (necesitaAjuste)
            {
                // .normalized mantiene la dirección corregida, 
                // y al multiplicar por magnitudActual recuperamos la velocidad que tenía.
                rb.linearVelocity = vel.normalized * magnitudActual;
            }
        }

        /// <summary>Acelera la pelota sin pasar del tope.</summary>
        private void IncrementarVelocidad()
        {
            rapidez = Mathf.Min(rapidez * multiplicadorVelocidad, velocidadMaxima);
            MantenerRapidez();
        }

        /// <summary>Restaura la rapidez fijada tras un rebote.</summary>
        private void MantenerRapidez()
        {
            rb.linearVelocity = rb.linearVelocity.normalized * rapidez;
        }

        /// <summary>Sonido y sacudida al marcar gol.</summary>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Porteria"))
            {
                AudioManager.Instance.PlaySound(sfxFail, 0.3f);
                // Sacudida fuerte al marcar gol
                if (camShake != null) camShake.Shake(0.2f, 0.2f);
            }
        }
    }
}
