using NUnit.Framework;
using UnityEngine;

namespace Pong.Tests
{
    /// <summary>Lista de resoluciones que ofrece la pantalla de opciones.</summary>
    public class AjustesTests
    {
        [Test]
        public void LosTamanosSalenSinRepetirYOrdenados()
        {
            var disponibles = new[]
            {
                new Resolution { width = 1920, height = 1080 },
                new Resolution { width = 1280, height = 720 },
                new Resolution { width = 1920, height = 1080 }
            };

            var tamanos = Ajustes.Tamanos(disponibles, new Vector2Int(1600, 900));

            CollectionAssert.AreEqual(new[]
            {
                new Vector2Int(1280, 720), new Vector2Int(1600, 900), new Vector2Int(1920, 1080)
            }, tamanos);
        }
    }
}
