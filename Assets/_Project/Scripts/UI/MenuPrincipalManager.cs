using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Menú principal: cambia entre sus pantallas, guarda el modo elegido y entra en la partida.
    /// La entrada propia está en EntradaMenu; la carga de escenas y el cierre, en Escenas.
    /// </summary>
    public class MenuPrincipalManager : MonoBehaviour
    {
        [Header("Pantallas")]
        [Tooltip("Pantalla con Jugar y Salir.")]
        [SerializeField] private PantallaMenu principal;
        [Tooltip("Pantalla con un botón por modo de juego.")]
        [SerializeField] private PantallaMenu modos;

        [Header("Botones")]
        [Tooltip("Abre la pantalla de modos.")]
        [SerializeField] private Button botonJugar;
        [Tooltip("Cierra el juego.")]
        [SerializeField] private Button botonSalir;
        [Tooltip("Vuelve de los modos a la pantalla principal.")]
        [SerializeField] private Button botonVolver;

        [Header("Entrada")]
        [Tooltip("Entrada del menú que no cubre el EventSystem.")]
        [SerializeField] private EntradaMenu entrada;

        private PantallaMenu actual;
        private GameObject ultimoSeleccionado;
        private bool entrando;

        void OnEnable()
        {
            if (entrada == null) return;

            entrada.AlConfirmar += ConfirmarSeleccionado;
            entrada.AlSalir += AtrasOSalir;
            entrada.AlVolver += Volver;
        }

        void OnDisable()
        {
            if (entrada == null) return;

            entrada.AlConfirmar -= ConfirmarSeleccionado;
            entrada.AlSalir -= AtrasOSalir;
            entrada.AlVolver -= Volver;
        }

        /// <summary>Conecta los botones y abre la pantalla principal.</summary>
        IEnumerator Start()
        {
            Cursor.visible = true; // La partida lo oculta; en el menú se usa el ratón

            if (principal == null || modos == null || entrada == null || EventSystem.current == null)
            {
                Debug.LogError("Al menú le falta una pantalla, la entrada o el EventSystem.", this);
                enabled = false;
                yield break;
            }

            botonJugar.onClick.AddListener(() => Abrir(modos, modos.PrimerBoton));
            botonVolver.onClick.AddListener(Volver);
            botonSalir.onClick.AddListener(Escenas.SalirDelJuego);

            // Enter, mando y ratón llegan por onClick; Espacio también, a través de Submit
            foreach (BotonModo botonModo in modos.GetComponentsInChildren<BotonModo>(true))
            {
                BotonModo elegido = botonModo;
                elegido.GetComponent<Button>().onClick.AddListener(() => Elegir(elegido));
            }

            modos.Ocultar();
            yield return null; // El EventSystem necesita un fotograma antes de seleccionar
            Abrir(principal, principal.PrimerBoton);
        }

        /// <summary>Recupera la selección si se pierde, por ejemplo al hacer clic fuera.</summary>
        void Update()
        {
            if (entrando || actual == null) return;

            GameObject seleccionado = EventSystem.current.currentSelectedGameObject;

            if (seleccionado != null) ultimoSeleccionado = seleccionado;
            else if (ultimoSeleccionado != null) EventSystem.current.SetSelectedGameObject(ultimoSeleccionado);
        }

        /// <summary>Cambia de pantalla y selecciona un botón de la nueva.</summary>
        private void Abrir(PantallaMenu pantalla, Button seleccionado)
        {
            if (actual != null) actual.Ocultar();

            actual = pantalla;
            actual.Mostrar();

            ultimoSeleccionado = seleccionado.gameObject;
            EventSystem.current.SetSelectedGameObject(null);
            EventSystem.current.SetSelectedGameObject(ultimoSeleccionado);
        }

        private void Volver()
        {
            if (!entrando && actual == modos) Abrir(principal, botonJugar);
        }

        /// <summary>Esc o Start: vuelve atrás y, en la pantalla principal, cierra el juego.</summary>
        private void AtrasOSalir()
        {
            if (entrando) return;

            if (actual == modos) Volver();
            else Escenas.SalirDelJuego();
        }

        private void ConfirmarSeleccionado()
        {
            if (entrando || ultimoSeleccionado == null) return;

            ExecuteEvents.Execute(ultimoSeleccionado, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
        }

        /// <summary>Guarda el modo del botón, bloquea el menú y entra en la partida.</summary>
        private void Elegir(BotonModo botonModo)
        {
            if (entrando) return;

            if (botonModo.Modo == null)
            {
                Debug.LogError($"El botón {botonModo.name} no tiene un modo de juego asignado.", botonModo);
                return;
            }

            GameSettings.Modo = botonModo.Modo;
            entrando = true;
            Escenas.CargarPartida();
        }
    }
}
