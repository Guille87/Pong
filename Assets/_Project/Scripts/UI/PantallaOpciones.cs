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

        [Header("Pantalla")]
        [Tooltip("Pantalla completa o ventana.")]
        [SerializeField] private SelectorOpcion modoPantalla;
        [Tooltip("Resolución del juego.")]
        [SerializeField] private SelectorOpcion resolucion;

        [Header("Sonido")]
        [Tooltip("Deslizador de volumen; cada paso es un 10 %.")]
        [SerializeField] private Slider volumen;
        [Tooltip("Texto con el porcentaje de volumen.")]
        [SerializeField] private TMP_Text porcentaje;

        private List<Vector2Int> tamanos;

        void Awake()
        {
            tamanos = Ajustes.Tamanos(Screen.resolutions, new Vector2Int(Screen.width, Screen.height),
                                      new Vector2Int(Display.main.systemWidth, Display.main.systemHeight));

            modoPantalla.Preparar(new[] { "Pantalla completa", "Ventana" }, Screen.fullScreen ? 0 : 1);
            resolucion.Preparar(tamanos.Select(t => $"{t.x} × {t.y}").ToArray(),
                                tamanos.IndexOf(new Vector2Int(Screen.width, Screen.height)));

            volumen.wholeNumbers = true;
            volumen.minValue = 0;
            volumen.maxValue = PasosVolumen;
            volumen.SetValueWithoutNotify(Mathf.Round(Ajustes.Volumen * PasosVolumen));
            EscribirPorcentaje();

            modoPantalla.AlCambiar += _ => AplicarPantalla();
            resolucion.AlCambiar += _ => AplicarPantalla();
            volumen.onValueChanged.AddListener(CambiarVolumen);
        }

        /// <summary>Guarda en disco al salir de la pantalla.</summary>
        void OnDisable() => PlayerPrefs.Save();

        private void AplicarPantalla()
        {
            Vector2Int tamano = tamanos[resolucion.Indice];
            FullScreenMode modo = modoPantalla.Indice == 0 ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
            Screen.SetResolution(tamano.x, tamano.y, modo);
        }

        private void CambiarVolumen(float pasos)
        {
            Ajustes.Volumen = pasos / PasosVolumen;
            EscribirPorcentaje();
        }

        private void EscribirPorcentaje() => porcentaje.text = $"{Mathf.RoundToInt(volumen.value) * 100 / PasosVolumen} %";
    }
}
