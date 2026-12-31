using UnityEngine;

namespace Pong
{
    /// <summary>Quién maneja una pala.</summary>
    public enum TipoControl { Humano, CPU, Desactivado }

    /// <summary>
    /// Datos de un modo de juego: el texto de su botón y quién maneja cada pala.
    /// Se crean con Assets &gt; Create &gt; Pong &gt; Modo de juego.
    /// </summary>
    [CreateAssetMenu(fileName = "Modo_Nuevo", menuName = "Pong/Modo de juego")]
    public class ModoJuego : ScriptableObject
    {
        [Header("Menú")]
        [Tooltip("Texto del botón en el menú principal.")]
        [SerializeField] private string nombre;

        [Header("Equipo izquierdo")]
        [Tooltip("Pala exterior izquierda.")]
        [SerializeField] private TipoControl jugador1 = TipoControl.Humano;
        [Tooltip("Pala interior izquierda.")]
        [SerializeField] private TipoControl jugador3 = TipoControl.Desactivado;

        [Header("Equipo derecho")]
        [Tooltip("Pala exterior derecha.")]
        [SerializeField] private TipoControl jugador2 = TipoControl.CPU;
        [Tooltip("Pala interior derecha.")]
        [SerializeField] private TipoControl jugador4 = TipoControl.Desactivado;

        /// <summary>Texto del botón en el menú.</summary>
        public string Nombre => nombre;

        /// <summary>True si juega alguna de las palas interiores.</summary>
        public bool EsPorEquipos => jugador3 != TipoControl.Desactivado || jugador4 != TipoControl.Desactivado;

        /// <summary>Indica quién maneja una pala.</summary>
        /// <param name="indice">Número de jugador empezando en 0 (0 es el jugador 1).</param>
        /// <returns>El control de esa pala; desactivada si el número no existe.</returns>
        public TipoControl Control(int indice)
        {
            switch (indice)
            {
                case 0: return jugador1;
                case 1: return jugador2;
                case 2: return jugador3;
                case 3: return jugador4;
                default: return TipoControl.Desactivado;
            }
        }
    }
}
