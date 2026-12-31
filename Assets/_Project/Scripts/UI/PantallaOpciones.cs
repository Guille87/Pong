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

        private List<Vector2Int> tamanos;

        private static Vector2Int Monitor => new Vector2Int(Display.main.systemWidth, Display.main.systemHeight);

        void Awake()
        {
            volumen.wholeNumbers = true;
            volumen.minValue = 0;
            volumen.maxValue = PasosVolumen;

            modoPantalla.AlCambiar += _ => AplicarPantalla();
            resolucion.AlCambiar += _ => AplicarPantalla();
            volumen.onValueChanged.AddListener(CambiarVolumen);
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

            tamanos = Ajustes.Tamanos(Screen.resolutions, sinBordes ? Monitor : pantalla, Monitor);

            modoPantalla.Preparar(NombresModos, modo);
            MostrarResolucion(sinBordes ? Monitor : pantalla, sinBordes);
            if (sinBordes && pantalla != Monitor) AplicarPantalla();

            volumen.SetValueWithoutNotify(Mathf.Round(Ajustes.Volumen * PasosVolumen));
            EscribirPorcentaje();
        }

        /// <summary>Guarda en disco al salir de la pantalla.</summary>
        void OnDisable() => PlayerPrefs.Save();

        /// <summary>
        /// Aplica el modo y la resolución elegidos. Sin bordes usa siempre la del monitor:
        /// con otra menor, Unity estira la imagen y se ve borrosa.
        /// </summary>
        private void AplicarPantalla()
        {
            FullScreenMode modo = Modos[modoPantalla.Indice];
            bool sinBordes = modo == FullScreenMode.FullScreenWindow;
            Vector2Int tamano = sinBordes ? Monitor : tamanos[resolucion.Indice];

            MostrarResolucion(tamano, sinBordes);
            Screen.SetResolution(tamano.x, tamano.y, modo);
        }

        private void MostrarResolucion(Vector2Int tamano, bool fija)
        {
            if (!tamanos.Contains(tamano)) tamanos.Add(tamano);

            resolucion.Preparar(tamanos.Select(t => $"{t.x} × {t.y}").ToArray(), tamanos.IndexOf(tamano));
            filaResolucion.interactable = !fija;
            filaResolucion.alpha = fija ? OpacidadBloqueada : 1f;
        }

        private void CambiarVolumen(float pasos)
        {
            Ajustes.Volumen = pasos / PasosVolumen;
            EscribirPorcentaje();
        }

        private void EscribirPorcentaje() => porcentaje.text = $"{Mathf.RoundToInt(volumen.value) * 100 / PasosVolumen} %";
    }
}
