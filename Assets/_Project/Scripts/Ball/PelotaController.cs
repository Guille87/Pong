using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

namespace Pong
{
    /// <summary>Contra qué ha chocado la pelota.</summary>
    public enum TipoGolpe { Pala, Obstaculo, Pared, Porteria }

    /// <summary>
    /// Saque, rebotes y velocidad de la pelota. Avisa de cada golpe; el sonido y la sacudida
    /// están en PelotaEfectos.
    /// </summary>
    public class PelotaController : MonoBehaviour
    {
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
        // Los cuerpos cinemáticos en movimiento alteran el rebote; la rapidez la fija el juego
        private float rapidez;

        private const float MIN_ANG = 25f;
        private const float MAX_ANG = 40f;

        /// <summary>La pelota ha chocado o ha entrado en una portería.</summary>
        public event Action<TipoGolpe> AlGolpear;

        void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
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

        /// <summary>Avisa de que ha entrado en una portería. Lo llama Porteria, que detecta el gol.</summary>
        public void EntrarEnPorteria() => AlGolpear?.Invoke(TipoGolpe.Porteria);

        /// <summary>Ajusta la velocidad según lo golpeado y avisa del golpe.</summary>
        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("Pala")) // Tag genérico para todas las palas
            {
                IncrementarVelocidad();
                CorregirAnguloVertical();
                AlGolpear?.Invoke(TipoGolpe.Pala);
            }
            else if (collision.gameObject.CompareTag("Circulos"))
            {
                MantenerRapidez();
                CorregirAnguloVertical();
                AlGolpear?.Invoke(TipoGolpe.Obstaculo);
            }
            else
            {
                MantenerRapidez();
                AlGolpear?.Invoke(TipoGolpe.Pared);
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
    }
}
