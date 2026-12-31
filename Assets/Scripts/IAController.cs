using UnityEngine;

/// <summary>Control de una pala por la IA: decide cuánto moverse para seguir la pelota.</summary>
[RequireComponent(typeof(PalaMotor))]
public class IAController : MonoBehaviour
{
    [SerializeField] private float velocidad = 10f;
    [SerializeField] private float margenError = 0.2f;

    private Transform pelota;

    private bool esEquipoIzquierdo;
    private PalaMotor motor;

    void Awake()
    {
        motor = GetComponent<PalaMotor>();
    }

    void Start()
    {
        // Determinamos el equipo basándonos en su posición inicial en X
        esEquipoIzquierdo = transform.position.x < 0;
    }

    void FixedUpdate()
    {
        if (pelota == null)
        {
            GameObject objetoPelota = GameObject.FindGameObjectWithTag("Pelota");
            if (objetoPelota != null)
            {
                pelota = objetoPelota.transform;
            }
            else
            {
                return; // Si sigue sin existir/estar activa, salimos del Update este frame
            }
        }

        float objetivoY = 0; // Por defecto, el objetivo es el centro

        if (PelotaEstaDelante())
        {
            // Si la pelota está delante, la perseguimos
            objetivoY = pelota.position.y;
        }
        else
        {
            // Si la pelota está detrás, el objetivo se queda en 0 (el centro)
            objetivoY = 0;
        }

        MoverHacia(objetivoY);
    }

    private bool PelotaEstaDelante()
    {
        if (esEquipoIzquierdo)
        {
            // Para el equipo izquierdo, "delante" es que la pelota tenga una X mayor que la pala
            return pelota.position.x > transform.position.x;
        }
        else
        {
            // Para el equipo derecho, "delante" es que la pelota tenga una X menor que la pala
            return pelota.position.x < transform.position.x;
        }
    }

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
