using UnityEngine;

namespace Pong
{
    /// <summary>Cálculos sobre el recorrido de la pelota. No depende de la escena.</summary>
    public static class Trayectoria
    {
        /// <summary>
        /// Altura a la que la pelota cruzará una vertical, contando los rebotes en las
        /// paredes de arriba y abajo. No tiene en cuenta obstáculos ni palas.
        /// </summary>
        /// <param name="posicion">Posición actual de la pelota.</param>
        /// <param name="velocidad">Velocidad actual; debe tener componente horizontal.</param>
        /// <param name="x">Vertical en la que se quiere saber la altura.</param>
        /// <param name="limite">Altura máxima que alcanza el centro de la pelota.</param>
        public static float AlturaEn(Vector2 posicion, Vector2 velocidad, float x, float limite)
        {
            float tiempo = (x - posicion.x) / velocidad.x;
            float sinParedes = posicion.y + velocidad.y * tiempo;

            // Cada rebote refleja el recorrido: se pliega la recta dentro del campo
            float plegada = Mathf.Repeat(sinParedes + limite, 4f * limite);
            if (plegada > 2f * limite) plegada = 4f * limite - plegada;
            return plegada - limite;
        }
    }
}
