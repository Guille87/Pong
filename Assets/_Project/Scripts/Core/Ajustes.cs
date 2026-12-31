using System.Collections.Generic;
using UnityEngine;

namespace Pong
{
    /// <summary>
    /// Opciones del jugador. Se guardan con PlayerPrefs, salvo la resolución y el modo de
    /// pantalla, que los recuerda el propio reproductor de Unity.
    /// </summary>
    public static class Ajustes
    {
        private const string ClaveVolumen = "volumen";
        private const string ClaveSacudida = "sacudida";
        private const string ClaveEstela = "estela";
        private const string ClavePuntos = "puntosParaGanar";

        /// <summary>Puntos para ganar mientras el jugador no elija otros.</summary>
        public const int PuntosPorDefecto = 10;

        /// <summary>Puntos para ganar que se ofrecen en las opciones.</summary>
        public static readonly int[] PuntosPosibles = { 3, 5, 10, 15, 21 };

        /// <summary>Si la cámara se sacude al golpear un obstáculo y al marcar gol.</summary>
        public static bool Sacudida
        {
            get => PlayerPrefs.GetInt(ClaveSacudida, 1) == 1;
            set => PlayerPrefs.SetInt(ClaveSacudida, value ? 1 : 0);
        }

        /// <summary>Si la pelota deja estela.</summary>
        public static bool Estela
        {
            get => PlayerPrefs.GetInt(ClaveEstela, 1) == 1;
            set => PlayerPrefs.SetInt(ClaveEstela, value ? 1 : 0);
        }

        /// <summary>Puntos que necesita un lado para ganar la partida.</summary>
        public static int PuntosParaGanar
        {
            get => Mathf.Max(1, PlayerPrefs.GetInt(ClavePuntos, PuntosPorDefecto));
            set => PlayerPrefs.SetInt(ClavePuntos, Mathf.Max(1, value));
        }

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
        /// Tamaños de pantalla con la proporción del monitor, sin repetir (Unity da uno por
        /// cada frecuencia de refresco) y de menor a mayor. El actual se incluye siempre.
        /// Con otra proporción, en pantalla completa la imagen se encogería y movería.
        /// </summary>
        /// <param name="disponibles">Resoluciones que admite el monitor.</param>
        /// <param name="actual">Tamaño que se está usando.</param>
        /// <param name="monitor">Tamaño nativo del monitor.</param>
        public static List<Vector2Int> Tamanos(IEnumerable<Resolution> disponibles, Vector2Int actual, Vector2Int monitor)
        {
            var tamanos = new List<Vector2Int> { actual };

            foreach (Resolution resolucion in disponibles)
            {
                var tamano = new Vector2Int(resolucion.width, resolucion.height);
                // El margen admite tamaños como 1366 × 768, que no son 16:9 exactos
                float diferencia = Mathf.Abs((float)tamano.x / tamano.y - (float)monitor.x / monitor.y);
                if (diferencia < 0.01f && !tamanos.Contains(tamano)) tamanos.Add(tamano);
            }

            tamanos.Sort((a, b) => a.x != b.x ? a.x.CompareTo(b.x) : a.y.CompareTo(b.y));
            return tamanos;
        }

        /// <summary>
        /// Tamaños que caben en una ventana con su borde y su barra de título: los menores
        /// que el monitor. Si no hay ninguno, se devuelven todos.
        /// </summary>
        /// <param name="tamanos">Tamaños posibles, de menor a mayor.</param>
        /// <param name="monitor">Tamaño nativo del monitor.</param>
        public static List<Vector2Int> TamanosDeVentana(List<Vector2Int> tamanos, Vector2Int monitor)
        {
            List<Vector2Int> caben = tamanos.FindAll(t => t.x < monitor.x && t.y < monitor.y);
            return caben.Count > 0 ? caben : tamanos;
        }

        /// <summary>Aplica el volumen guardado al arrancar el juego.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        private static void AplicarAlArrancar() => AudioListener.volume = Volumen;
    }
}
