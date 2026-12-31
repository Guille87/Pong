using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>Conecta los controles de la pantalla de opciones con los ajustes.</summary>
    public class PantallaOpciones : MonoBehaviour
    {
        private const int PasosVolumen = 10;
        private const float OpacidadBloqueada = 0.4f;

        [Header("Pantalla")]
        [Tooltip("Pantalla completa, sin bordes o ventana.")]
        [SerializeField] private SelectorOpcion modoPantalla;
        [Tooltip("Resolución del juego.")]
        [SerializeField] private SelectorOpcion resolucion;
        [Tooltip("Grupo de la fila de resolución, para atenuarla y bloquearla sin bordes.")]
        [SerializeField] private CanvasGroup filaResolucion;

        [Header("Partida")]
        [Tooltip("Puntos que hay que marcar para ganar.")]
        [SerializeField] private SelectorOpcion puntos;

        [Header("Accesibilidad")]
        [Tooltip("Activa o quita la sacudida de cámara.")]
        [SerializeField] private SelectorOpcion sacudida;
        [Tooltip("Activa o quita la estela de la pelota.")]
        [SerializeField] private SelectorOpcion estela;

        [Header("Sonido")]
        [Tooltip("Deslizador de volumen; cada paso es un 10 %.")]
        [SerializeField] private Slider volumen;
        [Tooltip("Texto con el porcentaje de volumen.")]
        [SerializeField] private TMP_Text porcentaje;

        /// <summary>Modos de pantalla, en el orden en que se ofrecen.</summary>
        private static readonly FullScreenMode[] Modos =
        {
            FullScreenMode.ExclusiveFullScreen, FullScreenMode.FullScreenWindow, FullScreenMode.Windowed
        };

        private static readonly string[] NombresModos = { "Pantalla completa", "Sin bordes", "Ventana" };
        private static readonly string[] NoSi = { "No", "Sí" }; // El índice 1 es activado

        private List<Vector2Int> todos;    // Los del monitor
        private List<Vector2Int> visibles; // Los que se ofrecen en el modo elegido

        private static Vector2Int Monitor => new Vector2Int(Display.main.systemWidth, Display.main.systemHeight);

        void Awake()
        {
            volumen.wholeNumbers = true;
            volumen.minValue = 0;
            volumen.maxValue = PasosVolumen;

            // Al cambiar de modo se parte de la resolución del monitor
            modoPantalla.AlCambiar += _ => AplicarPantalla(Monitor);
            resolucion.AlCambiar += indice => AplicarPantalla(visibles[indice]);
            volumen.onValueChanged.AddListener(CambiarVolumen);
            puntos.AlCambiar += indice => Ajustes.PuntosParaGanar = Ajustes.PuntosPosibles[indice];
            sacudida.AlCambiar += indice => Ajustes.Sacudida = indice == 1;
            estela.AlCambiar += indice => Ajustes.Estela = indice == 1;
        }

        /// <summary>
        /// Lee el estado actual cada vez que se abre, porque Alt+Enter puede haber
        /// cambiado el modo.
        /// </summary>
        void OnEnable()
        {
            int modo = System.Array.IndexOf(Modos, Screen.fullScreenMode);
            if (modo < 0) modo = System.Array.IndexOf(Modos, FullScreenMode.FullScreenWindow);
            bool sinBordes = Modos[modo] == FullScreenMode.FullScreenWindow;
            var pantalla = new Vector2Int(Screen.width, Screen.height);

            todos = Ajustes.Tamanos(Screen.resolutions, sinBordes ? Monitor : pantalla, Monitor);
            if (!todos.Contains(Monitor)) todos.Add(Monitor);

            modoPantalla.Preparar(NombresModos, modo);
            Vector2Int tamano = MostrarResolucion(sinBordes ? Monitor : pantalla);
            if (tamano != pantalla) Screen.SetResolution(tamano.x, tamano.y, Modos[modo]);

            volumen.SetValueWithoutNotify(Mathf.Round(Ajustes.Volumen * PasosVolumen));
            EscribirPorcentaje();

            int elegido = System.Array.IndexOf(Ajustes.PuntosPosibles, Ajustes.PuntosParaGanar);
            if (elegido < 0) elegido = System.Array.IndexOf(Ajustes.PuntosPosibles, Ajustes.PuntosPorDefecto);
            puntos.Preparar(Ajustes.PuntosPosibles.Select(p => p.ToString()).ToArray(), elegido);
            sacudida.Preparar(NoSi, Ajustes.Sacudida ? 1 : 0);
            estela.Preparar(NoSi, Ajustes.Estela ? 1 : 0);
        }

        /// <summary>Guarda en disco al salir de la pantalla.</summary>
        void OnDisable() => PlayerPrefs.Save();

        /// <summary>
        /// Aplica el modo elegido con la resolución pedida, o con la mayor que admita.
        /// </summary>
        private void AplicarPantalla(Vector2Int pedido)
        {
            Vector2Int tamano = MostrarResolucion(pedido);
            Screen.SetResolution(tamano.x, tamano.y, Modos[modoPantalla.Indice]);
        }

        /// <summary>
        /// Rellena el selector de resolución según el modo. Sin bordes queda fijo en la del
        /// monitor, porque con otra menor Unity estira la imagen y se ve borrosa. En ventana
        /// solo se ofrecen las que caben.
        /// </summary>
        /// <returns>La resolución que queda elegida.</returns>
        private Vector2Int MostrarResolucion(Vector2Int pedido)
        {
            FullScreenMode modo = Modos[modoPantalla.Indice];
            bool fija = modo == FullScreenMode.FullScreenWindow;
            visibles = modo == FullScreenMode.Windowed ? Ajustes.TamanosDeVentana(todos, Monitor) : todos;

            int indice = visibles.IndexOf(fija ? Monitor : pedido);
            if (indice < 0) indice = visibles.Count - 1;

            resolucion.Preparar(visibles.Select(t => $"{t.x} × {t.y}").ToArray(), indice);
            filaResolucion.interactable = !fija;
            filaResolucion.alpha = fija ? OpacidadBloqueada : 1f;
            return visibles[indice];
        }

        private void CambiarVolumen(float pasos)
        {
            Ajustes.Volumen = pasos / PasosVolumen;
            EscribirPorcentaje();
        }

        private void EscribirPorcentaje() => porcentaje.text = $"{Mathf.RoundToInt(volumen.value) * 100 / PasosVolumen} %";
    }
}
