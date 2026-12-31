using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Pong
{
    /// <summary>
    /// Menú principal: sigue la selección, guarda el modo elegido y entra en la partida.
    /// El cursor, la entrada y la carga de escenas están en CursorMenu, EntradaMenu y Escenas.
    /// </summary>
    public class MenuPrincipalManager : MonoBehaviour
    {
        [Header("Referencias")]
        [Tooltip("Cursor que señala el botón seleccionado.")]
        [SerializeField] private CursorMenu cursor;
        [Tooltip("Entrada del menú que no cubre el EventSystem.")]
        [SerializeField] private EntradaMenu entrada;
        [Tooltip("Padre de los botones de modo; el primero queda seleccionado al abrir.")]
        [SerializeField] private RectTransform contenedorBotones;

        [Header("Transición")]
        [Tooltip("Espera tras el parpadeo antes de cargar la partida, en segundos.")]
        [Min(0f)]
        [SerializeField] private float pausaAntesDeEntrar = 0.2f;

        private GameObject ultimoSeleccionado;
        private bool seleccionando;

        void OnEnable()
        {
            if (entrada == null) return;

            entrada.AlConfirmar += ConfirmarSeleccionado;
            entrada.AlSalir += Salir;
        }

        void OnDisable()
        {
            if (entrada == null) return;

            entrada.AlConfirmar -= ConfirmarSeleccionado;
            entrada.AlSalir -= Salir;
        }

        /// <summary>Conecta los botones y selecciona el primero cuando el layout está ordenado.</summary>
        IEnumerator Start()
        {
            Cursor.visible = true; // La partida lo oculta; en el menú se usa el ratón

            if (cursor == null || entrada == null || EventSystem.current == null)
            {
                Debug.LogError("Al menú le falta el cursor, la entrada o el EventSystem.", this);
                enabled = false;
                yield break;
            }

            if (contenedorBotones == null) contenedorBotones = GetComponent<RectTransform>();
            cursor.Visible = false;

            // Enter, mando y ratón llegan por onClick; Espacio también, a través de Submit
            foreach (Button boton in contenedorBotones.GetComponentsInChildren<Button>())
            {
                GameObject objetivo = boton.gameObject;
                boton.onClick.AddListener(() => Elegir(objetivo));
            }

            if (contenedorBotones.childCount == 0) yield break;

            ultimoSeleccionado = contenedorBotones.GetChild(0).gameObject;
            EventSystem.current.SetSelectedGameObject(ultimoSeleccionado);

            // El Layout Group necesita un momento para colocar los botones
            yield return new WaitForSeconds(0.05f);

            cursor.Senalar(ultimoSeleccionado);
            cursor.Visible = true;
        }

        void Update()
        {
            if (!seleccionando) SeguirSeleccion();
        }

        /// <summary>Mueve el cursor al botón seleccionado y recupera la selección si se pierde.</summary>
        private void SeguirSeleccion()
        {
            GameObject actual = EventSystem.current.currentSelectedGameObject;

            if (actual == null)
            {
                if (ultimoSeleccionado != null) EventSystem.current.SetSelectedGameObject(ultimoSeleccionado);
            }
            else if (actual != ultimoSeleccionado)
            {
                ultimoSeleccionado = actual;
                cursor.Senalar(actual);
            }
        }

        private void ConfirmarSeleccionado()
        {
            if (seleccionando || ultimoSeleccionado == null) return;

            ExecuteEvents.Execute(ultimoSeleccionado, new BaseEventData(EventSystem.current), ExecuteEvents.submitHandler);
        }

        private void Salir()
        {
            if (!seleccionando) Application.Quit();
        }

        /// <summary>Guarda el modo del botón, bloquea el menú y entra en la partida.</summary>
        private void Elegir(GameObject objetivo)
        {
            if (seleccionando) return;

            BotonModo botonModo = objetivo.GetComponent<BotonModo>();
            if (botonModo == null || botonModo.Modo == null)
            {
                Debug.LogError($"El botón {objetivo.name} no tiene un modo de juego asignado.", objetivo);
                return;
            }

            GameSettings.Modo = botonModo.Modo;
            seleccionando = true;
            ultimoSeleccionado = objetivo;
            cursor.Senalar(objetivo);
            // Bloquea más pulsaciones para que no cambie el modo durante el parpadeo
            EventSystem.current.enabled = false;
            StartCoroutine(Entrar());
        }

        private IEnumerator Entrar()
        {
            yield return cursor.Parpadear();
            yield return new WaitForSeconds(pausaAntesDeEntrar);
            Escenas.CargarPartida();
        }
    }
}
