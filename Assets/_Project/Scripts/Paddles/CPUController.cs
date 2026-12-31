using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Control de una pala por la CPU. Para que se parezca a una persona, tarda un poco en
    /// reaccionar, acelera y frena, va primero a una zona aproximada y la afina según se
    /// acerca la pelota, se equivoca a veces y vuelve al centro cuando la pelota se aleja.
    /// </summary>
    [RequireComponent(typeof(PalaMotor))]
    public class CPUController : MonoBehaviour
    {
        // Cambio en la altura prevista a partir del cual se considera otra trayectoria
        private const float CambioDeTrayectoria = 0.3f;

        [Header("Movimiento")]
        [Tooltip("Velocidad máxima de la pala, en unidades por segundo.")]
        [Min(0f)]
        [SerializeField] private float velocidad = 10f;
        [Tooltip("Cuánto gana o pierde de velocidad por segundo. Más bajo, movimientos más suaves y lentos.")]
        [Min(1f)]
        [SerializeField] private float aceleracion = 60f;
        [Tooltip("Distancia vertical al objetivo que la CPU da por buena. Más alto, más fácil de batir.")]
        [Min(0f)]
        [SerializeField] private float margenError = 0.2f;

        [Header("Como una persona")]
        [Tooltip("Segundos que tarda en reaccionar cuando la pelota cambia de trayectoria.")]
        [Range(0f, 1f)]
        [SerializeField] private float tiempoReaccion = 0.18f;
        [Tooltip("Error máximo que queda cuando llega la pelota, en unidades. La pala mide 1.")]
        [Min(0f)]
        [SerializeField] private float errorMaximo = 0.6f;
        [Tooltip("Distancia horizontal a partir de la cual el error es el máximo; más cerca, falla menos.")]
        [Min(0.1f)]
        [SerializeField] private float distanciaErrorMaximo = 12f;
        [Tooltip("Desviación añadida al principio, que se va corrigiendo según se acerca la pelota.")]
        [Min(0f)]
        [SerializeField] private float errorInicial = 1.2f;

        [Header("Campo")]
        [Tooltip("Altura máxima que alcanza el centro de la pelota, para calcular los rebotes.")]
        [Min(0.1f)]
        [SerializeField] private float alturaRebote = 4.72f;

        private Rigidbody2D pelota;
        private PalaMotor motor;

        private float objetivo;
        private float alturaPrevista;
        private float desvio;        // Error que se mantiene hasta el final
        private float desvioInicial; // Error que se va corrigiendo
        private float distanciaAlGolpe;
        private float velocidadActual;
        private float espera;
        private int sentido; // Hacia dónde iba la pelota: -1, 0 (quieta) o 1

        void Awake()
        {
            motor = GetComponent<PalaMotor>();
        }

        void OnEnable() => velocidadActual = 0f;

        void FixedUpdate()
        {
            if (pelota == null)
            {
                GameObject objeto = GameObject.FindGameObjectWithTag("Pelota");
                if (objeto == null) return; // La pelota está desactivada entre partidas
                pelota = objeto.GetComponent<Rigidbody2D>();
            }

            Pensar();
            MoverHacia(objetivo);
        }

        /// <summary>Decide a qué altura quiere estar la pala.</summary>
        private void Pensar()
        {
            Vector2 velocidadPelota = pelota.gameObject.activeInHierarchy ? pelota.linearVelocity : Vector2.zero;
            int sentidoActual = Mathf.Abs(velocidadPelota.x) < 0.01f ? 0 : (int)Mathf.Sign(velocidadPelota.x);

            // Viene hacia esta pala si avanza en la dirección en la que está respecto a ella
            float x = transform.position.x;
            bool seAcerca = sentidoActual != 0 && (x - pelota.position.x) * sentidoActual > 0f;
            float prevista = seAcerca ? Trayectoria.AlturaEn(pelota.position, velocidadPelota, x, alturaRebote) : 0f;

            bool golpeNuevo = sentidoActual != sentido;
            if (golpeNuevo || Mathf.Abs(prevista - alturaPrevista) > CambioDeTrayectoria)
            {
                espera = tiempoReaccion;
                if (golpeNuevo)
                {
                    distanciaAlGolpe = Mathf.Abs(x - pelota.position.x);
                    float lejania = Mathf.Clamp01(distanciaAlGolpe / distanciaErrorMaximo);
                    desvio = Random.Range(-errorMaximo, errorMaximo) * lejania;
                    desvioInicial = Random.Range(-errorInicial, errorInicial) * lejania;
                }
            }

            sentido = sentidoActual;
            alturaPrevista = prevista;

            // Mientras no ha reaccionado sigue yendo a donde iba
            if (espera > 0f) espera -= Time.fixedDeltaTime;
            else if (seAcerca)
            {
                float queda = Mathf.Clamp01(Mathf.Abs(x - pelota.position.x) / Mathf.Max(0.1f, distanciaAlGolpe));
                objetivo = prevista + desvio + desvioInicial * queda;
            }
            else objetivo = 0f;
        }

        /// <summary>Acerca la pala a la altura objetivo, acelerando y frenando.</summary>
        private void MoverHacia(float objetivoY)
        {
            float diferencia = motor.Limitar(objetivoY) - motor.PosicionY;
            velocidadActual = SiguienteVelocidad(velocidadActual, diferencia, margenError,
                                                 velocidad, aceleracion, Time.fixedDeltaTime);
            motor.Desplazar(velocidadActual * Time.fixedDeltaTime);
        }

        /// <summary>
        /// Velocidad para el siguiente paso: cambia como mucho lo que permite la aceleración
        /// y baja al acercarse, para no pasarse del objetivo.
        /// </summary>
        /// <param name="actual">Velocidad actual, con signo.</param>
        /// <param name="diferencia">Distancia al objetivo, con signo.</param>
        /// <param name="margen">Distancia al objetivo que se da por buena.</param>
        /// <param name="maxima">Tope de velocidad.</param>
        /// <param name="aceleracion">Cambio máximo de velocidad por segundo.</param>
        /// <param name="paso">Duración del paso en segundos.</param>
        public static float SiguienteVelocidad(float actual, float diferencia, float margen,
                                               float maxima, float aceleracion, float paso)
        {
            float distancia = Mathf.Max(0f, Mathf.Abs(diferencia) - margen);
            // La que permite frenar a tiempo, sin recorrer en un paso más de lo que falta:
            // así sigue una pelota lenta a su ritmo y no a saltos
            float cambio = aceleracion * paso;
            float frenando = Mathf.Sqrt(cambio * cambio + 2f * aceleracion * distancia) - cambio;
            float deseada = Mathf.Min(maxima, frenando, distancia / paso);

            return Mathf.MoveTowards(actual, Mathf.Sign(diferencia) * deseada, cambio);
        }
    }
}
