using UnityEngine;

/// <summary>
/// Mueve la pala en vertical dentro de los límites del campo. No decide hacia dónde:
/// eso lo hacen PalaController (jugador) e IAController (IA).
/// Va en Pala_Base junto a un Rigidbody2D cinemático con Interpolate.
/// </summary>
[RequireComponent(typeof(Rigidbody2D))]
public class PalaMotor : MonoBehaviour
{
    [SerializeField] private float limiteInferior = -4.3f;
    [SerializeField] private float limiteSuperior = 4.3f;

    private Rigidbody2D rb;

    public float PosicionY => rb.position.y;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    /// <summary>Avanza la distancia indicada (con signo). Llamar desde FixedUpdate.</summary>
    public void Desplazar(float distancia)
    {
        Vector2 posicion = rb.position;
        posicion.y = Mathf.Clamp(posicion.y + distancia, limiteInferior, limiteSuperior);
        rb.MovePosition(posicion);
    }

    /// <summary>Coloca la pala de golpe, sin interpolar. Sirve aunque la pala esté desactivada.</summary>
    public void Colocar(Vector3 posicion)
    {
        GetComponent<Rigidbody2D>().position = posicion;
        transform.position = posicion;
    }
}
