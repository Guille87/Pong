using UnityEngine;
using UnityEngine.InputSystem;

namespace Pong
{
    /// <summary>Prepara las cuatro palas según GameSettings y recuerda dónde empezaron.</summary>
    public class PaddleSetup : MonoBehaviour
    {
        [Header("Palas")]
        [Tooltip("Palas en orden de jugador: 1 y 3 a la izquierda, 2 y 4 a la derecha.")]
        [SerializeField] private GameObject[] palas;

        [Tooltip("Modo que se usa al darle a Play en MainScene sin pasar por el menú.")]
        [SerializeField] private ModoJuego modoPorDefecto;

        private Vector3[] posicionesIniciales;

        /// <summary>Guarda las posiciones iniciales y configura cada pala.</summary>
        void Awake()
        {
            posicionesIniciales = new Vector3[palas.Length];
            for (int i = 0; i < palas.Length; i++) posicionesIniciales[i] = palas[i].transform.position;

            if (GameSettings.Modo == null) GameSettings.Modo = modoPorDefecto;
            for (int i = 0; i < palas.Length; i++) ConfigurarPala(i, GameSettings.Modo.Control(i));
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
        void ConfigurarPala(int index, TipoControl tipo)
        {
            GameObject pala = palas[index];

            switch (tipo)
            {
                case TipoControl.Humano:
                    pala.SetActive(true);
                    pala.GetComponent<PalaController>().enabled = true;
                    pala.GetComponent<CPUController>().enabled = false;
                    // Si es humano, el PlayerInput debe estar activo
                    pala.GetComponent<PlayerInput>().enabled = true;
                    break;

                case TipoControl.CPU:
                    pala.SetActive(true);
                    pala.GetComponent<PalaController>().enabled = false;
                    pala.GetComponent<CPUController>().enabled = true;
                    pala.GetComponent<PlayerInput>().enabled = false;
                    break;

                case TipoControl.Desactivado:
                    pala.SetActive(false);
                    break;
            }
        }
    }
}
