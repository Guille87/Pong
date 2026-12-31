using NUnit.Framework;
using UnityEngine;

namespace Pong.Tests
{
    /// <summary>Cálculo de la altura a la que llegará la pelota.</summary>
    public class TrayectoriaTests
    {
        [Test]
        public void SinRebotesSigueLaRecta()
        {
            float altura = Trayectoria.AlturaEn(new Vector2(0f, 1f), new Vector2(10f, 5f), 4f, 5f);

            Assert.AreEqual(3f, altura, 0.001f);
        }

        [Test]
        public void RebotaEnLaParedDeArriba()
        {
            // En línea recta llegaría a 7: se pasa 2 del límite y baja esas 2
            float altura = Trayectoria.AlturaEn(new Vector2(0f, 3f), new Vector2(10f, 10f), 4f, 5f);

            Assert.AreEqual(3f, altura, 0.001f);
        }

        [Test]
        public void RebotaEnLasDosParedesYHaciaLaIzquierda()
        {
            // En línea recta llegaría a -17: rebota abajo, arriba y queda en 3
            float altura = Trayectoria.AlturaEn(new Vector2(0f, -1f), new Vector2(-10f, -20f), -8f, 5f);

            Assert.AreEqual(3f, altura, 0.001f);
        }
    }
}
