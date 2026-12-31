using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace Pong.Tests
{
    /// <summary>Los assets de modo de juego dicen lo que promete su botón.</summary>
    public class ModoJuegoTests
    {
        private const string Carpeta = "Assets/_Project/Data/Modes/";

        // Una letra por jugador, del 1 al 4: H humano, I IA, - desactivado
        [TestCase("Modo1_1vsIA", "HI--", false)]
        [TestCase("Modo2_1vs1", "HH--", false)]
        [TestCase("Modo3_1y1IAvs2IA", "HIII", true)]
        [TestCase("Modo4_1y1IAvs1y1IA", "HHII", true)]
        [TestCase("Modo5_2vs2IA", "HIHI", true)]
        [TestCase("Modo6_2vs1y1IA", "HHHI", true)]
        [TestCase("Modo7_2vs2", "HHHH", true)]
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
                case TipoControl.IA: return 'I';
                default: return '-';
            }
        }
    }
}
