using System.Collections.Generic;
using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Opciones del jugador. El volumen se guarda con PlayerPrefs; la resolución y el
    /// modo de pantalla los recuerda el propio reproductor de Unity.
    /// </summary>
    public static class Ajustes
    {
        private const string ClaveVolumen = "volumen";

        /// <summary>Volumen general, de 0 a 1. Al cambiarlo se aplica y se guarda.</summary>
        public static float Volumen
        {
            get => Mathf.Clamp01(PlayerPrefs.GetFloat(ClaveVolumen, 1f));
            set
            {
                PlayerPrefs.SetFloat(ClaveVolumen, Mathf.Clamp01(value));
                AudioListener.volume = Volumen;
            }
        }

        /// <summary>
        /// Tamaños de pantalla sin repetir (Unity da uno por cada frecuencia de refresco),
        /// de menor a mayor. El actual se incluye siempre.
        /// </summary>
        /// <param name="disponibles">Resoluciones que admite el monitor.</param>
        /// <param name="actual">Tamaño que se está usando.</param>
        public static List<Vector2Int> Tamanos(IEnumerable<Resolution> disponibles, Vector2Int actual)
        {
            var tamanos = new List<Vector2Int> { actual };

            foreach (Resolution resolucion in disponibles)
            {
                var tamano = new Vector2Int(resolucion.width, resolucion.height);
                if (!tamanos.Contains(tamano)) tamanos.Add(tamano);
            }

            tamanos.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            return tamanos;
        }

        /// <summary>Aplica el volumen guardado al arrancar el juego.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AplicarAlArrancar() => AudioListener.volume = Volumen;
    }
}
