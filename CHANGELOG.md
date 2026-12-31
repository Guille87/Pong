# Changelog

El formato sigue [Keep a Changelog](https://keepachangelog.com/es-ES/1.1.0/) y el proyecto usa [Versionado Semántico](https://semver.org/lang/es/).

## [Unreleased]

## [0.7.0] - 2026-12-31

### Added

- Icono del juego.
- Pantalla de opciones: pantalla completa, sin bordes o ventana, resolución y volumen.
- En Opciones se eligen los puntos para ganar y se pueden quitar la sacudida de cámara y la estela.

### Changed

- Menú nuevo, con una pantalla principal y otra para elegir el modo, botones resaltados y transiciones suaves.
- El juego pasa a Unity 6.7.
- `Esc` (o Start en el mando) durante la partida vuelve al menú; desde el menú cierra el juego.
- En pantallas que no son 16:9 se muestran franjas negras para que el campo se vea entero.
- Los textos de la partida y los marcadores están centrados.
- El mensaje de saque dice «ESPACIO» en lugar de «SPACE».
- El menú ofrece tres modos: un jugador contra la CPU, uno contra otro y cooperativo, para dos personas como máximo.
- La máquina se llama «CPU» en lugar de «IA».
- La CPU juega más como una persona: tarda en reaccionar, a veces calcula mal y ya se le puede ganar.
- Las palas de la CPU aceleran y frenan, y afinan su posición según se acerca la pelota.
- En cooperativo, el segundo jugador usa las flechas `↑` / `↓`.

### Fixed

- Las palas de la CPU ya no se mueven a saltos cuando la pelota sube o baja despacio.
- En 16:10 y 4:3 las palas ya no quedan cortadas ni fuera de la pantalla.
- El modo cooperativo tiene ahora las dos palas de la CPU.
- Se puede empezar una partida haciendo clic en el menú.
- Al volver a jugar, las palas empiezan en el centro.
- Las palas, los obstáculos móviles y la pelota se mueven con más suavidad y precisión.

## [0.6.0] - 2026-04-23

### Added

- Estela de la pelota.
- Sacudida de cámara al golpear un obstáculo y al marcar gol.

### Changed

- La IA solo persigue la pelota cuando la tiene delante; si la tiene detrás, vuelve al centro.

### Fixed

- La pelota ya no acumula velocidad por lanzamientos repetidos ni se queda rebotando casi en horizontal.

## [0.5.1] - 2026-04-23

### Changed

- Las palas tienen color según el equipo.

### Fixed

- La pelota ya no se queda rebotando casi en vertical contra los obstáculos.

## [0.5.0] - 2026-04-23

### Added

- Menú principal con siete modos de juego, de 1 contra 1 a 2 contra 2.
- Palas controladas por la IA.
- Mensaje en pantalla para lanzar la pelota.

### Changed

- El mensaje de victoria distingue entre partidas individuales y por equipos.

## [0.4.1] - 2026-04-23

### Changed

- La velocidad de la pelota tiene ahora un máximo.

## [0.4.0] - 2026-04-22

### Added

- Soporte para mando.

### Changed

- El juego pasa a Unity 6.4.

## [0.3.0] - 2024-11-24

### Added

- Fin de partida a los 10 puntos, con mensaje del ganador y reinicio con la tecla `R`.

## [0.2.0] - 2024-11-24

### Added

- Efectos de sonido al golpear las palas y las paredes y al marcar gol.

## [0.1.0] - 2024-11-24

### Added

- Partida de Pong con hasta cuatro palas, marcador y obstáculos fijos y móviles.
- La pelota acelera con cada golpe de pala.
- Lanzamiento con `Espacio` y salida con `Esc`.
