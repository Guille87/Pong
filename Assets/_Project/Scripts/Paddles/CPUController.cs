using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Control de una pala por la CPU. Para que se parezca a una persona, tarda un poco en
    /// reaccionar, calcula con cierto error dónde llegará la pelota y vuelve al centro
    /// cuando la pelota se aleja.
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
        [Tooltip("Distancia vertical al objetivo que la CPU da por buena. Más alto, más fácil de batir.")]
        [Min(0f)]
        [SerializeField] private float margenError = 0.2f;

        [Header("Como una persona")]
        [Tooltip("Segundos que tarda en reaccionar cuando la pelota cambia de trayectoria.")]
        [Range(0f, 1f)]
        [SerializeField] private float tiempoReaccion = 0.18f;
        [Tooltip("Error máximo al calcular dónde llegará la pelota, en unidades. La pala mide 1.")]
        [Min(0f)]
        [SerializeField] private float errorMaximo = 0.6f;
        [Tooltip("Distancia horizontal a partir de la cual el error es el máximo; más cerca, falla menos.")]
        [Min(0.1f)]
        [SerializeField] private float distanciaErrorMaximo = 12f;

        [Header("Campo")]
        [Tooltip("Altura máxima que alcanza el centro de la pelota, para calcular los rebotes.")]
        [Min(0.1f)]
        [SerializeField] private float alturaRebote = 4.72f;

        private Rigidbody2D pelota;
        private PalaMotor motor;

        private float objetivo;
        private float alturaPrevista;
        private float desvio;
        private float espera;
        private int sentido; // Hacia dónde iba la pelota: -1, 0 (quieta) o 1

        void Awake()
        {
            motor = GetComponent<PalaMotor>();
        }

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
                    float lejania = Mathf.Clamp01(Mathf.Abs(x - pelota.position.x) / distanciaErrorMaximo);
                    desvio = Random.Range(-errorMaximo, errorMaximo) * lejania;
                }
            }

            sentido = sentidoActual;
            alturaPrevista = prevista;

            // Mientras no ha reaccionado sigue yendo a donde iba
            if (espera > 0f) espera -= Time.fixedDeltaTime;
            else objetivo = seAcerca ? prevista + desvio : 0f;
        }

        /// <summary>Acerca la pala a la altura objetivo sin superar la velocidad máxima.</summary>
        private void MoverHacia(float objetivoY)
        {
            float diferenciaY = objetivoY - motor.PosicionY;
            float sobrante = Mathf.Abs(diferenciaY) - margenError;

            if (sobrante <= 0f) return;

            // Avanza solo lo que sobra del margen (con el tope de velocidad): si la pelota
            // sube despacio, la pala la sigue a su ritmo en lugar de moverse a saltos
            float paso = Mathf.Min(sobrante, velocidad * Time.fixedDeltaTime);
            motor.Desplazar(Mathf.Sign(diferenciaY) * paso);
        }
    }
}
