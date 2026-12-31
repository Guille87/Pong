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

        private static void Pulsar(string boton) => GameObject.Find(boton).GetComponent<Button>().onClick.Invoke();

        private static string Seleccionado() => EventSystem.current.currentSelectedGameObject.name;
    }
}
