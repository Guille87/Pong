using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Pong.Tests
{
    /// <summary>Los assets de modo de juego dicen lo que promete su botón.</summary>
    public class ModoJuegoTests
    {
        private const string Carpeta = "Assets/_Project/Data/Modes/";

        // Una letra por jugador, del 1 al 4: H humano, C CPU, - desactivado
        [TestCase("Modo1_VsCPU", "HC--", false)]
        [TestCase("Modo2_Versus", "HH--", false)]
        [TestCase("Modo3_Cooperativo", "HCHC", true)]
        public void CadaModoConfiguraSusPalas(string asset, string palas, bool porEquipos)
        {
            ModoJuego modo = AssetDatabase.LoadAssetAtPath<ModoJuego>(Carpeta + asset + ".asset");
            Assert.IsNotNull(modo, "No existe el asset " + asset);

            string controles = new string(Enumerable.Range(0, 4).Select(i => Letra(modo.Control(i))).ToArray());

            Assert.AreEqual(palas, controles);
            Assert.AreEqual(porEquipos, modo.EsPorEquipos);
        }

        [Test]
        public void TodosLosModosTienenNombre()
        {
            string[] guids = AssetDatabase.FindAssets("t:ModoJuego");
            Assert.IsNotEmpty(guids);

            foreach (string guid in guids)
            {
                ModoJuego modo = AssetDatabase.LoadAssetAtPath<ModoJuego>(AssetDatabase.GUIDToAssetPath(guid));
                Assert.IsFalse(string.IsNullOrWhiteSpace(modo.Nombre), modo.name);
            }
        }

        private static char Letra(TipoControl control)
        {
            switch (control)
            {
                case TipoControl.Humano: return 'H';
                case TipoControl.CPU: return 'C';
                default: return '-';
            }
        }
    }
}
