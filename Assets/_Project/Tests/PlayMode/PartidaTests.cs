using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Pong.Tests
{
    /// <summary>Flujo de la partida sobre la escena real: saque, gol, final y reinicio.</summary>
    public class PartidaTests
    {
        private static int Meta => Ajustes.PuntosParaGanar; // La que tenga elegida quien lanza el test

        private GameManager partida;
        private PelotaController pelota;

        [UnitySetUp]
        public IEnumerator CargarPartida()
        {
            GameSettings.Modo = null; // La escena usa su modo por defecto
            yield return SceneManager.LoadSceneAsync("MainScene");
            yield return null;

            partida = Object.FindAnyObjectByType<GameManager>();
            pelota = Object.FindAnyObjectByType<PelotaController>(FindObjectsInactive.Include);
        }

        [UnityTest]
        public IEnumerator AlEmpezarEsperaElSaqueSinPelota()
        {
            Assert.AreEqual(EstadoPartida.EsperandoSaque, partida.Estado);
            Assert.IsFalse(pelota.gameObject.activeSelf);
            yield break;
        }

        [UnityTest]
        public IEnumerator SinEstelaLaPelotaNoLaDibuja()
        {
            bool anterior = Ajustes.Estela; // Para no cambiar las preferencias de quien lanza el test
            Ajustes.Estela = false;

            partida.Sacar();
            bool dibujada = pelota.GetComponent<TrailRenderer>().enabled;
            Ajustes.Estela = anterior;

            Assert.IsFalse(dibujada);
            yield break;
        }

        [UnityTest]
        public IEnumerator SacarPoneLaPelotaEnJuego()
        {
            partida.Sacar();

            Assert.AreEqual(EstadoPartida.EnJuego, partida.Estado);
            Assert.IsTrue(pelota.gameObject.activeSelf);
            yield break;
        }

        [UnityTest]
        public IEnumerator LaPelotaEnLaPorteriaDerechaPuntuaUnaVezALaIzquierda()
        {
            partida.Sacar();
            yield return new WaitForFixedUpdate();

            Vector2 porteria = GameObject.Find("LimiteDerecho").GetComponent<Collider2D>().bounds.center;
            pelota.GetComponent<Rigidbody2D>().position = porteria;
            for (int i = 0; i < 5; i++) yield return new WaitForFixedUpdate();

            Assert.AreEqual(1, partida.PuntosIzquierdo);
            Assert.AreEqual(0, partida.PuntosDerecho);
        }

        [UnityTest]
        public IEnumerator AlLlegarALaMetaTerminaYReiniciarVuelveAlSaque()
        {
            partida.Sacar();
            for (int i = 0; i < Meta; i++) partida.SumarPuntoP2();

            Assert.AreEqual(EstadoPartida.Terminada, partida.Estado);
            Assert.AreEqual(Meta, partida.PuntosDerecho);
            Assert.IsFalse(pelota.gameObject.activeSelf);

            partida.Reiniciar();

            Assert.AreEqual(EstadoPartida.EsperandoSaque, partida.Estado);
            Assert.AreEqual(0, partida.PuntosDerecho);
            yield break;
        }

        [UnityTest]
        public IEnumerator ReiniciarNoHaceNadaConLaPartidaEnJuego()
        {
            partida.Sacar();
            partida.SumarPuntoP1();

            partida.Reiniciar();

            Assert.AreEqual(EstadoPartida.EnJuego, partida.Estado);
            Assert.AreEqual(1, partida.PuntosIzquierdo);
            yield break;
        }
    }
}
