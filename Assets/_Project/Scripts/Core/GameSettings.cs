/// <summary>Modo de juego elegido en el menú, que la partida lee al cargarse.</summary>
public static class GameSettings
{
    /// <summary>Quién maneja cada pala.</summary>
    public enum ControlType { Humano, IA, Desactivado }

    /// <summary>Jugador 1: lado izquierdo, pala exterior.</summary>
    public static ControlType P1 = ControlType.Humano;
    /// <summary>Jugador 2: lado derecho, pala exterior.</summary>
    public static ControlType P2 = ControlType.IA;
    /// <summary>Jugador 3: lado izquierdo, pala interior.</summary>
    public static ControlType P3 = ControlType.Desactivado;
    /// <summary>Jugador 4: lado derecho, pala interior.</summary>
    public static ControlType P4 = ControlType.Desactivado;
}
