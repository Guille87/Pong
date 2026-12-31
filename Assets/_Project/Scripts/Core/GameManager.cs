using UnityEngine;

namespace Pong
{
    /// <summary>Momento en el que está la partida.</summary>
    public enum EstadoPartida { EsperandoSaque, EnJuego, Terminada }

    /// <summary>
    /// Dirige la partida: saque, puntos, victoria, reinicio y vuelta al menú.
    /// La puntuación está en Marcador y la entrada en EntradaPartida.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        [Header("Referencias")]
        [Tooltip("Gestor de los textos de la partida.")]
        [SerializeField] private UIManager uiManager;
        [Tooltip("Pelota de la escena; se desactiva mientras no hay partida en curso.")]
        [SerializeField] private PelotaController pelota;
        [Tooltip("Configurador de las palas, usado para recolocarlas al reiniciar.")]
        [SerializeField] private PaddleSetup palas;
        [Tooltip("Acciones de saque, reinicio y salida.")]
        [SerializeField] private EntradaPartida entrada;

        [Header("Ajustes")]
        [Tooltip("Puntos que necesita un lado para ganar la partida.")]
        [Min(1)]
        [SerializeField] private int puntosParaGanar = 10;

        private Marcador marcador;

        /// <summary>Momento actual de la partida.</summary>
        public EstadoPartida Estado { get; private set; }

        /// <summary>Puntos del lado izquierdo.</summary>
        public int PuntosIzquierdo => marcador.Izquierdo;

        /// <summary>Puntos del lado derecho.</summary>
        public int PuntosDerecho => marcador.Derecho;

        void Awake()
        {
            marcador = new Marcador(puntosParaGanar);
        }

        void OnEnable()
        {
            entrada.AlLanzar += Sacar;
            entrada.AlReiniciar += Reiniciar;
            entrada.AlSalir += Salir;
        }

        void OnDisable()
        {
            entrada.AlLanzar -= Sacar;
            entrada.AlReiniciar -= Reiniciar;
            entrada.AlSalir -= Salir;
        }

        void Start()
        {
            Cursor.visible = false;
            PrepararSaque();
        }

        /// <summary>Punto para la izquierda. Lo llama la portería derecha desde el Inspector.</summary>
        public void SumarPuntoP1() => ProcesarPunto(Lado.Izquierdo);

        /// <summary>Punto para la derecha. Lo llama la portería izquierda desde el Inspector.</summary>
        public void SumarPuntoP2() => ProcesarPunto(Lado.Derecho);

        /// <summary>Pone el marcador a cero, oculta la pelota y recoloca las palas.</summary>
        private void PrepararSaque()
        {
            Estado = EstadoPartida.EsperandoSaque;
            marcador.Reiniciar();
            uiManager.ActualizarPuntuacion(marcador.Izquierdo, marcador.Derecho);
            uiManager.OcultarMensajes();
            uiManager.ToggleStartText(true);
            pelota.gameObject.SetActive(false);
            palas.Recolocar();
        }

        /// <summary>Primer saque, hacia un lado al azar. Solo vale mientras se espera el saque.</summary>
        public void Sacar()
        {
            if (Estado != EstadoPartida.EsperandoSaque) return;

            Estado = EstadoPartida.EnJuego;
            pelota.gameObject.SetActive(true);
            uiManager.ToggleStartText(false);
            pelota.LanzarDesdeCentro(Random.value > 0.5f ? 1 : -1);
        }

        /// <summary>Suma el punto y decide si la partida termina o se saca de nuevo.</summary>
        private void ProcesarPunto(Lado lado)
        {
            if (Estado != EstadoPartida.EnJuego) return;

            marcador.Anotar(lado);
            uiManager.ActualizarPuntuacion(marcador.Izquierdo, marcador.Derecho);

            if (marcador.Ganador is Lado ganador) Terminar(ganador);
            // El saque va hacia quien ha encajado el punto
            else pelota.LanzarDesdeCentro(lado == Lado.Izquierdo ? 1 : -1);
        }

        private void Terminar(Lado ganador)
        {
            Estado = EstadoPartida.Terminada;
            pelota.gameObject.SetActive(false);
            uiManager.MostrarMensajeVictoria(ganador);
        }

        /// <summary>Prepara otra partida. Solo vale con la anterior terminada.</summary>
        public void Reiniciar()
        {
            if (Estado == EstadoPartida.Terminada) PrepararSaque();
        }

        // Desde la partida se vuelve al menú; el juego se cierra desde allí
        private void Salir() => Escenas.CargarMenu();
    }
}
