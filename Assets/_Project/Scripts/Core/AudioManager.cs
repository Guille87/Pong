using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Punto único para reproducir efectos de sonido. Sobrevive al cambio de escena y
    /// solo existe una instancia.
    /// </summary>
    [RequireComponent(typeof(AudioSource))]
    public class AudioManager : MonoBehaviour
    {
        /// <summary>Instancia activa del gestor de audio.</summary>
        public static AudioManager Instance { get; private set; }
        private AudioSource audioSource;

        /// <summary>Se queda como instancia única; si ya hay otra, se destruye.</summary>
        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            audioSource = GetComponent<AudioSource>();
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>Reproduce un clip una vez, sin cortar los que ya suenan. Ignora clips nulos.</summary>
        /// <param name="clip">Sonido que se reproduce.</param>
        /// <param name="volume">Volumen de 0 a 1.</param>
        public void PlaySound(AudioClip clip, float volume = 1f)
        {
            if (clip != null) audioSource.PlayOneShot(clip, volume);
        }
    }
}
