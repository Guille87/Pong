using UnityEngine;

/// <summary>
/// Mantiene el campo completo en cualquier pantalla, con franjas negras si la proporción
/// no coincide con la del diseño. Va en la Main Camera de MainScene. Los Canvas usan
/// Canvas Scaler > Screen Match Mode = Expand para escalar igual.
/// </summary>
[RequireComponent(typeof(Camera))]
public class EncuadreCamara : MonoBehaviour
{
    [SerializeField] private float anchoDiseno = 16f;
    [SerializeField] private float altoDiseno = 9f;

    private Camera camara;
    private int anchoPantalla;
    private int altoPantalla;

    void Awake()
    {
        camara = GetComponent<Camera>();
        CrearFondo();
        Ajustar();
    }

    // La cámara principal solo pinta su recuadro: esta otra pinta de negro las franjas
    private void CrearFondo()
    {
        Camera fondo = new GameObject("CamaraFranjas").AddComponent<Camera>();
        fondo.depth = camara.depth - 1;
        fondo.clearFlags = CameraClearFlags.SolidColor;
        fondo.backgroundColor = Color.black;
        fondo.cullingMask = 0;
    }

    void Update()
    {
        if (Screen.width != anchoPantalla || Screen.height != altoPantalla) Ajustar();
    }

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
