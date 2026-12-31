using NUnit.Framework;

namespace Pong.Tests
{
    /// <summary>Puntuación y fin de partida.</summary>
    public class MarcadorTests
    {
        private const int Meta = 3;

        private Marcador marcador;

        [SetUp]
        public void CrearMarcador()
        {
            marcador = new Marcador(Meta);
        }

        [Test]
        public void EmpiezaACeroYSinGanador()
        {
            Assert.AreEqual(0, marcador.Izquierdo);
            Assert.AreEqual(0, marcador.Derecho);
            Assert.IsNull(marcador.Ganador);
        }

        [TestCase(Lado.Izquierdo, 1, 0)]
        [TestCase(Lado.Derecho, 0, 1)]
        public void AnotarSumaSoloAlLadoQueMarca(Lado lado, int izquierdo, int derecho)
        {
            marcador.Anotar(lado);

            Assert.AreEqual(izquierdo, marcador.Izquierdo);
            Assert.AreEqual(derecho, marcador.Derecho);
        }

        [TestCase(Lado.Izquierdo)]
        [TestCase(Lado.Derecho)]
        public void GanaQuienLlegaALaMetaYNoAntes(Lado lado)
        {
            Anotar(lado, Meta - 1);
            Assert.IsNull(marcador.Ganador);

            marcador.Anotar(lado);
            Assert.AreEqual(lado, marcador.Ganador);
        }

        [Test]
        public void ConLaPartidaGanadaNoSeSumanMasPuntos()
        {
            Anotar(Lado.Izquierdo, Meta);

            marcador.Anotar(Lado.Izquierdo);
            marcador.Anotar(Lado.Derecho);

            Assert.AreEqual(Meta, marcador.Izquierdo);
            Assert.AreEqual(0, marcador.Derecho);
        }

        [Test]
        public void ReiniciarDejaElMarcadorComoAlPrincipio()
        {
            Anotar(Lado.Derecho, Meta);

            marcador.Reiniciar();

            Assert.AreEqual(0, marcador.Izquierdo);
            Assert.AreEqual(0, marcador.Derecho);
            Assert.IsNull(marcador.Ganador);
        }

        private void Anotar(Lado lado, int veces)
        {
            for (int i = 0; i < veces; i++) marcador.Anotar(lado);
        }
    }
}
