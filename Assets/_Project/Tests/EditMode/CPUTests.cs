using NUnit.Framework;

namespace Pong.Tests
{
    /// <summary>Aceleración y frenada de las palas de la CPU.</summary>
    public class CPUTests
    {
        private const float Paso = 0.02f;

        [Test]
        public void ArrancaPocoAPoco()
        {
            float velocidad = CPUController.SiguienteVelocidad(0f, 5f, 0f, 10f, 60f, Paso);

            Assert.AreEqual(1.2f, velocidad, 0.001f);
        }

        [Test]
        public void LlegaAlObjetivoSinPasarseNiCambiarDeGolpe()
        {
            float posicion = 0f, velocidad = 0f;

            for (int i = 0; i < 100; i++)
            {
                float nueva = CPUController.SiguienteVelocidad(velocidad, 3f - posicion, 0f, 10f, 60f, Paso);
                Assert.LessOrEqual(System.Math.Abs(nueva - velocidad), 60f * Paso + 0.001f);
                velocidad = nueva;
                posicion += velocidad * Paso;
                Assert.LessOrEqual(posicion, 3.05f);
            }

            Assert.AreEqual(3f, posicion, 0.05f);
        }
    }
}
