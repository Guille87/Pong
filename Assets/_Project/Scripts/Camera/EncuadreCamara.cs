using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Mantiene el campo completo en cualquier pantalla, con franjas negras si la proporción
    /// no coincide con la del diseño. Va en la Main Camera de MainScene. Los Canvas usan
    /// Canvas Scaler > Screen Match Mode = Expand para escalar igual.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class EncuadreCamara : MonoBehaviour
    {
        [Header("Proporción de diseño")]
        [Tooltip("Parte horizontal de la proporción con la que se diseñó el campo (16 en 16:9).")]
        [Min(0.1f)]
        [SerializeField] private float anchoDiseno = 16f;
        [Tooltip("Parte vertical de la proporción con la que se diseñó el campo (9 en 16:9).")]
        [Min(0.1f)]
        [SerializeField] private float altoDiseno = 9f;

        private Camera camara;
        private int anchoPantalla;
        private int altoPantalla;

        /// <summary>Prepara la cámara de las franjas y ajusta el encuadre inicial.</summary>
        void Awake()
        {
            camara = GetComponent<Camera>();
            CrearFondo();
            Ajustar();
        }

        /// <summary>
        /// Crea una cámara por detrás que pinta de negro las franjas, porque la principal
        /// solo pinta su recuadro.
        /// </summary>
        private void CrearFondo()
        {
            Camera fondo = new GameObject("CamaraFranjas").AddComponent<Camera>();
            fondo.depth = camara.depth - 1;
            fondo.clearFlags = CameraClearFlags.SolidColor;
            fondo.backgroundColor = Color.black;
            fondo.cullingMask = 0;
        }

        /// <summary>Vuelve a encuadrar si cambia el tamaño de la ventana.</summary>
        void Update()
        {
            if (Screen.width != anchoPantalla || Screen.height != altoPantalla) Ajustar();
        }

        /// <summary>Recorta la cámara para conservar la proporción de diseño.</summary>
        private void Ajustar()
        {
            anchoPantalla = Screen.width;
            altoPantalla = Screen.height;

            float proporcion = ((float)anchoPantalla / altoPantalla) / (anchoDiseno / altoDiseno);

            camara.rect = proporcion < 1f
                ? new Rect(0f, (1f - proporcion) / 2f, 1f, proporcion)
                : new Rect((1f - 1f / proporcion) / 2f, 0f, 1f / proporcion, 1f);
        }
    }
}
