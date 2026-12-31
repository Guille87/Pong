using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;

namespace Pong.Tests
{
    /// <summary>Lista de resoluciones que ofrece la pantalla de opciones.</summary>
    public class AjustesTests
    {
        [Test]
        public void LosTamanosSalenConLaProporcionDelMonitorSinRepetirYOrdenados()
        {
            var disponibles = new[]
            {
                new Resolution { width = 1920, height = 1080 },
                new Resolution { width = 1280, height = 720 },
                new Resolution { width = 1920, height = 1080 },
                new Resolution { width = 1366, height = 768 },
                new Resolution { width = 1024, height = 768 },
                new Resolution { width = 1680, height = 1050 }
            };

            var tamanos = Ajustes.Tamanos(disponibles, new Vector2Int(1600, 900), new Vector2Int(1920, 1080));

            CollectionAssert.AreEqual(new[]
            {
                new Vector2Int(1280, 720), new Vector2Int(1366, 768), new Vector2Int(1600, 900), new Vector2Int(1920, 1080)
            }, tamanos);
        }

        [Test]
        public void EnVentanaSoloSeOfrecenTamanosMenoresQueElMonitor()
        {
            var tamanos = new List<Vector2Int> { new Vector2Int(1280, 720), new Vector2Int(1920, 1080) };

            var caben = Ajustes.TamanosDeVentana(tamanos, new Vector2Int(1920, 1080));

            CollectionAssert.AreEqual(new[] { new Vector2Int(1280, 720) }, caben);
        }
    }
}
