using UnityEngine;

namespace Pong
{
    /// <summary>Sonido y sacudida de cámara según contra qué golpea la pelota.</summary>
    [RequireComponent(typeof(PelotaController))]
    public class PelotaEfectos : MonoBehaviour
    {
        [Header("Sonidos")]
        [Tooltip("Sonido al golpear una pala.")]
        [SerializeField] private AudioClip sfxPaddle;
        [Tooltip("Sonido al rebotar en paredes y obstáculos.")]
        [SerializeField] private AudioClip sfxWall;
        [Tooltip("Sonido al entrar en una portería.")]
        [SerializeField] private AudioClip sfxFail;
        [Tooltip("Volumen de los rebotes.")]
        [Range(0f, 1f)]
        [SerializeField] private float volumenRebote = 0.2f;
        [Tooltip("Volumen del gol.")]
        [Range(0f, 1f)]
        [SerializeField] private float volumenGol = 0.3f;

        [Header("Sacudida al golpear un obstáculo")]
        [Tooltip("Duración en segundos.")]
        [Min(0f)]
        [SerializeField] private float duracionObstaculo = 0.12f;
        [Tooltip("Desplazamiento máximo, en unidades del mundo.")]
        [Min(0f)]
        [SerializeField] private float intensidadObstaculo = 0.07f;

        [Header("Sacudida al marcar gol")]
        [Tooltip("Duración en segundos.")]
        [Min(0f)]
        [SerializeField] private float duracionGol = 0.2f;
        [Tooltip("Desplazamiento máximo, en unidades del mundo.")]
        [Min(0f)]
        [SerializeField] private float intensidadGol = 0.2f;

        private PelotaController pelota;
        private CameraShake camShake;

        void Awake()
        {
            pelota = GetComponent<PelotaController>();
            if (Camera.main != null) camShake = Camera.main.GetComponent<CameraShake>();
            // Las opciones solo cambian en el menú, así que basta con mirarlo al cargar la partida
            if (TryGetComponent(out TrailRenderer estela)) estela.enabled = Ajustes.Estela;
        }

        // Suscrito mientras exista: la pelota se desactiva entre partidas
        void Start() => pelota.AlGolpear += Reaccionar;

        void OnDestroy() => pelota.AlGolpear -= Reaccionar;

        private void Reaccionar(TipoGolpe golpe)
        {
            switch (golpe)
            {
                case TipoGolpe.Pala:
                    Sonar(sfxPaddle, volumenRebote);
                    break;
                case TipoGolpe.Obstaculo:
                    Sonar(sfxWall, volumenRebote);
                    Sacudir(duracionObstaculo, intensidadObstaculo);
                    break;
                case TipoGolpe.Pared:
                    Sonar(sfxWall, volumenRebote);
                    break;
                case TipoGolpe.Porteria:
                    Sonar(sfxFail, volumenGol);
                    Sacudir(duracionGol, intensidadGol);
                    break;
            }
        }

        private static void Sonar(AudioClip clip, float volumen)
        {
            // Al jugar MainScene directamente puede no haber AudioManager
            if (AudioManager.Instance != null) AudioManager.Instance.PlaySound(clip, volumen);
        }

        private void Sacudir(float duracion, float intensidad)
        {
            if (camShake != null && Ajustes.Sacudida) camShake.Shake(duracion, intensidad);
        }
    }
}
