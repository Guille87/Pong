# Pong

[![Tests](https://github.com/Guille87/Pong/actions/workflows/tests.yml/badge.svg?branch=main)](https://github.com/Guille87/Pong/actions/workflows/tests.yml)
[![Versión](https://img.shields.io/github/v/tag/Guille87/Pong?label=versi%C3%B3n&sort=semver)](CHANGELOG.md)
[![Unity](https://img.shields.io/badge/Unity-6000.7.1f1-000000?logo=unity)](https://unity.com/releases/editor)
![Plataforma](https://img.shields.io/badge/plataforma-Windows-0078D4)
[![Licencia: MIT](https://img.shields.io/badge/licencia-MIT-green)](LICENSE)

Versión del clásico Pong en 2D hecha con Unity, para 1 o 2 personas, contra la CPU o entre ellas, con obstáculos en el campo.

**Versión:** 0.7.0 (en desarrollo). El detalle de cada versión está en el [historial de cambios](CHANGELOG.md).

## Características

- Tres modos de juego: un jugador contra la CPU, dos jugadores uno contra otro y dos jugadores en cooperativo contra la CPU.
- CPU que calcula dónde llegará la pelota, tarda en reaccionar, a veces se equivoca y vuelve al centro cuando la pelota se aleja.
- La pelota acelera con cada golpe de pala, hasta una velocidad máxima, y deja estela.
- Obstáculos circulares, fijos y móviles.
- Sacudida de cámara al golpear un obstáculo y al marcar gol.
- Efectos de sonido.
- Opciones de pantalla completa, sin bordes o ventana, resolución y volumen.
- Gana el primer equipo que llega a 3, 5, 10, 15 o 21 puntos, a elegir en Opciones (10 de partida).
- La sacudida de cámara y la estela se pueden desactivar en Opciones.

## Controles

| Acción | Teclado | Mando |
|---|---|---|
| Jugador 1 (izquierda) | `W` / `S` | Cruceta arriba / abajo |
| Jugador 2 (derecha, en versus) | `↑` / `↓` | Cruceta arriba / abajo |
| Compañero en cooperativo (izquierda) | `↑` / `↓` | Cruceta arriba / abajo |
| Elegir en el menú | `Enter`, `Espacio` o clic | Botón inferior (A / ✕) |
| Cambiar un valor en Opciones | `←` / `→` o clic | Cruceta izquierda / derecha |
| Volver a la pantalla anterior del menú | `Esc` | Botón derecho (B / ○) o Start |
| Lanzar la pelota | `Espacio` | Botón inferior (A / ✕) |
| Jugar otra vez al terminar | `R` | Botón superior (Y / △) |
| Volver al menú (en partida) | `Esc` | Start |
| Salir del juego (en el menú principal) | `Esc` | Start |

## Cómo ejecutarlo

1. Instala **Unity 6000.7.1f1** desde Unity Hub.
2. Clona el repositorio:

   ```
   git clone https://github.com/Guille87/Pong.git
   ```

3. En Unity Hub, pulsa **Add** y elige la carpeta del proyecto.
4. Abre `Assets/_Project/Scenes/MenuPrincipal.unity` y pulsa **Play**.

Para compilarlo: **File > Build Profiles**, elige la plataforma y pulsa **Build**. Las dos escenas ya están en la lista, con el menú en primer lugar.

Para lanzar los tests: **Window > General > Test Runner**, pestañas **EditMode** y **PlayMode**, **Run All** en cada una.

## Tecnologías

![Unity](https://img.shields.io/badge/Unity-6000.7.1f1-000000?style=for-the-badge&logo=unity&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![URP 2D](https://img.shields.io/badge/URP_2D-17.7.0-222C37?style=for-the-badge&logo=unity&logoColor=white)
![Input System](https://img.shields.io/badge/Input_System-6.7.0-222C37?style=for-the-badge&logo=unity&logoColor=white)
![TextMesh Pro](https://img.shields.io/badge/TextMesh_Pro-222C37?style=for-the-badge&logo=unity&logoColor=white)
![GitHub Actions](https://img.shields.io/badge/GitHub_Actions-2088FF?style=for-the-badge&logo=githubactions&logoColor=white)

- Unity 6000.7.1f1
- Universal Render Pipeline 2D (17.7.0)
- Input System (6.7.0)
- TextMesh Pro
- C#

## Estructura de carpetas

```
Assets/
├── _Project/        Contenido propio
│   ├── Art/         Icono del juego
│   ├── Audio/       Efectos de sonido
│   ├── Data/        Modos de juego (ScriptableObject)
│   ├── Fonts/       Fuente del juego
│   ├── Input/       Acciones de los controles
│   ├── Materials/   Effects (estela) y Physics (rebote de la pelota)
│   ├── Prefabs/     Paddles, Ball y Field (obstáculos y línea central)
│   ├── Scenes/      MenuPrincipal y MainScene
│   ├── Scripts/     Core, Paddles, Ball, Field, Camera y UI
│   └── Tests/       Pruebas automáticas (EditMode y PlayMode)
├── Settings/        Ajustes de URP
└── TextMesh Pro/    Recursos del paquete
Packages/         Dependencias de Unity
ProjectSettings/  Ajustes del proyecto
```

## Documentación

- [Tareas abiertas](TODO.md)
- [Ideas a futuro](ROADMAP.md)
- [Historial de cambios](CHANGELOG.md)
- [Cómo contribuir](CONTRIBUTING.md)

## Licencia

[MIT](LICENSE) © Guillermo Amado Díaz · oSiRiS Studio. Las fuentes y recursos de TextMesh Pro incluidos en `Assets/TextMesh Pro/` tienen sus propias licencias.
