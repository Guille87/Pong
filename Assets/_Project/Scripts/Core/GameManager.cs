using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

/// <summary>Dirige la partida: saque, puntuación, victoria, reinicio y vuelta al menú.</summary>
public class GameManager : MonoBehaviour
{
    [Header("Referencias")]
    [Tooltip("Gestor de los textos de la partida.")]
    [SerializeField] private UIManager uiManager;
    [Tooltip("Pelota de la escena; se desactiva mientras no hay partida en curso.")]
    [SerializeField] private PelotaController pelota;
    [Tooltip("Configurador de las palas, usado para recolocarlas al reiniciar.")]
    [SerializeField] private PaddleSetup palas;

    [Header("Ajustes")]
    [Tooltip("Puntos que necesita un lado para ganar la partida.")]
    [Min(1)]
    [SerializeField] private int puntosParaGanar = 10;

    private int p1Score;
    private int p2Score;
    private bool juegoEnCurso = false;
    private bool partidaTerminada = false;

    /// <summary>Oculta el cursor y deja la partida lista para el primer saque.</summary>
    void Start()
    {
        Cursor.visible = false;
        PrepararMenuInicio();
    }

    /// <summary>Pone el marcador a cero, oculta la pelota y recoloca las palas.</summary>
    private void PrepararMenuInicio()
    {
        p1Score = 0;
        p2Score = 0;
        juegoEnCurso = false;
        partidaTerminada = false;
        uiManager.ActualizarPuntuacion(0, 0);
        uiManager.OcultarMensajes();
        uiManager.ToggleStartText(true);
        pelota.gameObject.SetActive(false);
        palas.Recolocar();
    }

    /// <summary>Punto para la izquierda. Lo llama la portería derecha desde el Inspector.</summary>
    public void SumarPuntoP1() => ProcesarPunto(ref p1Score, 1);
    /// <summary>Punto para la derecha. Lo llama la portería izquierda desde el Inspector.</summary>
    public void SumarPuntoP2() => ProcesarPunto(ref p2Score, -1);

    /// <summary>Suma el punto y decide si la partida termina o se saca de nuevo.</summary>
    private void ProcesarPunto(ref int score, int direccionSiguienteSaque)
    {
        score++;
        uiManager.ActualizarPuntuacion(p1Score, p2Score);

        if (score >= puntosParaGanar)
        {
            int ganador = (p1Score >= puntosParaGanar) ? 1 : 2;
            TerminarJuego(ganador);
        }
        else
        {
            pelota.LanzarDesdeCentro(direccionSiguienteSaque);
        }
    }

    /// <summary>Detiene la partida y muestra quién ha ganado (1 izquierda, 2 derecha).</summary>
    private void TerminarJuego(int ganador)
    {
        juegoEnCurso = false;
        partidaTerminada = true;
        pelota.gameObject.SetActive(false);
        uiManager.MostrarMensajeVictoria(ganador);
    }

    /// <summary>Entrada de reinicio: solo actúa con la partida terminada.</summary>
    /// <param name="context">Contexto de la acción de reinicio.</param>
    public void OnReiniciar(InputAction.CallbackContext context)
    {
        if (context.started && partidaTerminada) ReiniciarPartida();
    }

    /// <summary>Entrada de salida: vuelve al menú; el juego se cierra desde allí.</summary>
    /// <param name="context">Contexto de la acción de salida.</param>
    public void OnSalir(InputAction.CallbackContext context)
    {
        // Desde la partida se vuelve al menú; el juego se cierra desde allí
        if (context.started) SceneManager.LoadScene("MenuPrincipal");
    }

    /// <summary>Entrada de saque: inicia la partida hacia un lado al azar.</summary>
    /// <param name="context">Contexto de la acción de saque.</param>
    public void OnLanzar(InputAction.CallbackContext context)
    {
        if (context.started && !juegoEnCurso && !partidaTerminada)
        {
            juegoEnCurso = true;
            pelota.gameObject.SetActive(true);
            uiManager.ToggleStartText(false);

            int direccionAleatoria = Random.value > 0.5f ? 1 : -1;
            pelota.LanzarDesdeCentro(direccionAleatoria);
        }
    }

    private void ReiniciarPartida()
    {
        PrepararMenuInicio();
    }
}
