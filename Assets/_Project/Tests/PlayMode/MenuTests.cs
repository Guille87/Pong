using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace Pong.Tests
{
    /// <summary>Navegación entre las pantallas del menú sobre la escena real.</summary>
    public class MenuTests
    {
        [UnitySetUp]
        public IEnumerator CargarMenu()
        {
            yield return SceneManager.LoadSceneAsync("MenuPrincipal");
            yield return null;
            yield return null;
        }

        [UnityTest]
        public IEnumerator AlAbrirEstaSeleccionadoJugar()
        {
            Assert.AreEqual("BotonJugar", Seleccionado());
            Assert.IsNull(GameObject.Find("PantallaModos"));
            yield break;
        }

        [UnityTest]
        public IEnumerator JugarMuestraLosModosYVolverRegresa()
        {
            Pulsar("BotonJugar");
            yield return null;

            Assert.IsNull(GameObject.Find("PantallaPrincipal"));
            Assert.AreEqual(3, Object.FindObjectsByType<BotonModo>(FindObjectsInactive.Exclude).Length);
            Assert.AreEqual("BotonVsCPU", Seleccionado());

            Pulsar("BotonVolver");
            yield return null;

            Assert.IsNull(GameObject.Find("PantallaModos"));
            Assert.AreEqual("BotonJugar", Seleccionado());
        }

        [UnityTest]
        public IEnumerator ElVolumenDeOpcionesSeAplicaYSeGuarda()
        {
            float anterior = Ajustes.Volumen; // Para no cambiar las preferencias de quien lanza el test

            Pulsar("BotonOpciones");
            yield return null;
            Assert.AreEqual("FilaModoPantalla", Seleccionado());

            Slider volumen = Object.FindAnyObjectByType<Slider>();
            volumen.value = anterior > 0.5f ? 3 : 7;

            Assert.AreEqual(volumen.value / 10f, AudioListener.volume, 0.001f);
            Assert.AreEqual(volumen.value / 10f, Ajustes.Volumen, 0.001f);
            Ajustes.Volumen = anterior;

            Pulsar("BotonVolverOpciones");
            yield return null;
            Assert.AreEqual("BotonOpciones", Seleccionado());
        }

        [UnityTest]
        public IEnumerator SinBordesBloqueaLaResolucion()
        {
            Pulsar("BotonOpciones");
            yield return null;

            var modo = GameObject.Find("FilaModoPantalla").GetComponent<SelectorOpcion>();
            var resolucion = GameObject.Find("FilaResolucion").GetComponent<SelectorOpcion>();

            while (modo.Indice != 1) modo.Cambiar(1); // Sin bordes
            Assert.IsFalse(resolucion.IsInteractable());
            Assert.AreEqual("FilaVolumen", modo.FindSelectableOnDown().transform.GetComponentInParent<Slider>().name);

            modo.Cambiar(1); // Ventana
            Assert.IsTrue(resolucion.IsInteractable());
        }

        [UnityTest]
        public IEnumerator LasOpcionesDePartidaYAccesibilidadSeGuardan()
        {
            // Para no cambiar las preferencias de quien lanza el test
            int puntos = Ajustes.PuntosParaGanar;
            bool sacudida = Ajustes.Sacudida, estela = Ajustes.Estela;

            Pulsar("BotonOpciones");
            yield return null;
            GameObject.Find("FilaPuntos").GetComponent<SelectorOpcion>().Cambiar(1);
            GameObject.Find("FilaSacudida").GetComponent<SelectorOpcion>().Cambiar(1);
            GameObject.Find("FilaEstela").GetComponent<SelectorOpcion>().Cambiar(1);

            int puntosNuevos = Ajustes.PuntosParaGanar;
            bool sacudidaNueva = Ajustes.Sacudida, estelaNueva = Ajustes.Estela;
            Ajustes.PuntosParaGanar = puntos;
            Ajustes.Sacudida = sacudida;
            Ajustes.Estela = estela;

            Assert.AreNotEqual(puntos, puntosNuevos);
            Assert.AreNotEqual(sacudida, sacudidaNueva);
            Assert.AreNotEqual(estela, estelaNueva);
        }

        private static void Pulsar(string boton) => GameObject.Find(boton).GetComponent<Button>().onClick.Invoke();

        private static string Seleccionado() => EventSystem.current.currentSelectedGameObject.name;
    }
}
