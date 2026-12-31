using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>Prepara las cuatro palas según GameSettings y recuerda dónde empezaron.</summary>
public class PaddleSetup : MonoBehaviour
{
    [Header("Palas")]
    [Tooltip("Palas en orden de jugador: 1 y 3 a la izquierda, 2 y 4 a la derecha.")]
    [SerializeField] private GameObject[] palas;

    private Vector3[] posicionesIniciales;

    /// <summary>Guarda las posiciones iniciales y configura cada pala.</summary>
    void Awake()
    {
        posicionesIniciales = new Vector3[palas.Length];
        for (int i = 0; i < palas.Length; i++) posicionesIniciales[i] = palas[i].transform.position;

        ConfigurarPala(0, GameSettings.P1);
        ConfigurarPala(1, GameSettings.P2);
        ConfigurarPala(2, GameSettings.P3);
        ConfigurarPala(3, GameSettings.P4);
    }

    /// <summary>Devuelve las palas a su posición inicial.</summary>
    public void Recolocar()
    {
        for (int i = 0; i < palas.Length; i++)
        {
            palas[i].GetComponent<PalaMotor>().Colocar(posicionesIniciales[i]);
        }
    }

    /// <summary>Activa en la pala el control que corresponde, o la desactiva.</summary>
    void ConfigurarPala(int index, GameSettings.ControlType tipo)
    {
        GameObject pala = palas[index];
        
        switch (tipo)
        {
            case GameSettings.ControlType.Humano:
                pala.SetActive(true);
                pala.GetComponent<PalaController>().enabled = true;
                pala.GetComponent<IAController>().enabled = false;
                // Si es humano, el PlayerInput debe estar activo
                pala.GetComponent<PlayerInput>().enabled = true;
                break;

            case GameSettings.ControlType.IA:
                pala.SetActive(true);
                pala.GetComponent<PalaController>().enabled = false;
                pala.GetComponent<IAController>().enabled = true;
                pala.GetComponent<PlayerInput>().enabled = false;
                break;

            case GameSettings.ControlType.Desactivado:
                pala.SetActive(false);
                break;
        }
    }
}
