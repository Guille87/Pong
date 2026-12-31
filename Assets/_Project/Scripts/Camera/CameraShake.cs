using System.Collections;
using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Sacude la cámara durante un instante como respuesta a golpes y goles.
    /// Va en la Main Camera de MainScene.
    /// </summary>
    public class CameraShake : MonoBehaviour
    {
        private Vector3 posicionOriginal;

        void Awake()
        {
            posicionOriginal = transform.localPosition;
        }

        /// <summary>
        /// Inicia una sacudida y cancela la anterior.
        /// duracion en segundos; intensidad en unidades del mundo.
        /// </summary>
        /// <param name="duracion">Tiempo que dura, en segundos.</param>
        /// <param name="intensidad">Desplazamiento máximo, en unidades del mundo.</param>
        public void Shake(float duracion, float intensidad)
        {
            StopAllCoroutines();
            StartCoroutine(ProcesoShake(duracion, intensidad));
        }

        /// <summary>Mueve la cámara al azar en cada fotograma hasta agotar la duración.</summary>
        private IEnumerator ProcesoShake(float duracion, float intensidad)
        {
            float tiempoTranscurrido = 0f;

            while (tiempoTranscurrido < duracion)
            {
                // Generamos un desplazamiento aleatorio
                float x = Random.Range(-1f, 1f) * intensidad;
                float y = Random.Range(-1f, 1f) * intensidad;

                // Se desplaza respecto a donde está la cámara, no respecto al origen
                transform.localPosition = posicionOriginal + new Vector3(x, y, 0f);

                tiempoTranscurrido += Time.deltaTime;
                yield return null; // Espera al siguiente frame
            }

            transform.localPosition = posicionOriginal;
        }
    }
}
