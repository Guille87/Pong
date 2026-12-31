using UnityEngine;
using UnityEngine.Events;

namespace Pong
{
    /// <summary>Zona de gol: el único sitio donde se detecta.</summary>
    public class Porteria : MonoBehaviour
    {
        [Header("Eventos")]
        [Tooltip("Qué ocurre al marcar. Enlazar con SumarPuntoP1 o SumarPuntoP2 de GameManager.")]
        [SerializeField] private UnityEvent alMarcarGol;

        /// <summary>Avisa a la pelota, para sus efectos, y lanza el evento del punto.</summary>
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out PelotaController pelota))
            {
                pelota.EntrarEnPorteria();
                alMarcarGol?.Invoke();
            }
        }
    }
}
