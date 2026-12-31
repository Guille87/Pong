namespace Pong
{
    /// <summary>Cada uno de los dos lados del campo.</summary>
    public enum Lado { Izquierdo, Derecho }

    /// <summary>
    /// Puntos de una partida y quién la ha ganado. No depende de la escena, así que se puede
    /// probar sin darle a Play.
    /// </summary>
    public class Marcador
    {
        private readonly int puntosParaGanar;

        /// <summary>Crea un marcador a cero.</summary>
        /// <param name="puntosParaGanar">Puntos que necesita un lado para ganar.</param>
        public Marcador(int puntosParaGanar)
        {
            this.puntosParaGanar = puntosParaGanar;
        }

        /// <summary>Puntos del lado izquierdo.</summary>
        public int Izquierdo { get; private set; }

        /// <summary>Puntos del lado derecho.</summary>
        public int Derecho { get; private set; }

        /// <summary>Lado que ha ganado, o null si la partida no se ha decidido.</summary>
        public Lado? Ganador
        {
            get
            {
                if (Izquierdo >= puntosParaGanar) return Lado.Izquierdo;
                if (Derecho >= puntosParaGanar) return Lado.Derecho;
                return null;
            }
        }

        /// <summary>Suma un punto a un lado. Con la partida ya ganada no hace nada.</summary>
        /// <param name="lado">Lado que ha marcado.</param>
        public void Anotar(Lado lado)
        {
            if (Ganador != null) return;

            if (lado == Lado.Izquierdo) Izquierdo++;
            else Derecho++;
        }

        /// <summary>Pone los dos lados a cero.</summary>
        public void Reiniciar()
        {
            Izquierdo = 0;
            Derecho = 0;
        }
    }
}
