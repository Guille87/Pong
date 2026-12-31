using UnityEngine;
using UnityEngine.Events;

namespace Pong
{
    /// <summary>Zona de gol: avisa cuando entra la pelota.</summary>
    public class Porteria : MonoBehaviour
    {
        [Header("Eventos")]
        [Tooltip("Qué ocurre al marcar. Enlazar con SumarPuntoP1 o SumarPuntoP2 de GameManager.")]
        [SerializeField] private UnityEvent alMarcarGol;

        /// <summary>Lanza el evento si lo que entra es la pelota.</summary>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag("Pelota"))
            {
                alMarcarGol?.Invoke();
            }
        }
    }
}
