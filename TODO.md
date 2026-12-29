# TODO

Solo lo abierto. Cuando una tarea se termina y se prueba, se borra de aquí.

## En proceso / siguiente

- [ ] Actualizar el proyecto de Unity 6000.4.0f1 a 6000.7.1f1. Hecho cuando abre sin errores, se puede jugar una partida y README refleja la versión.
- [ ] Añadir un servidor MCP para Unity para probar el juego desde el editor. Hecho cuando conecta y puede entrar en Play; su configuración local no se sube.

## Por hacer

### Errores (prioridad alta)

- [ ] Menú: el botón «2 Jugadores vs 2IA» configura 2 jugadores contra 1 sola IA (modo 5). Hecho cuando las palas en pantalla coinciden con el texto.
- [ ] `UIManager.cs`: en el modo 5 anuncia «JUGADOR 2 Y 4 GANAN» aunque no existe el jugador 4. Hecho cuando solo nombra a quienes juegan.
- [ ] `MenuPrincipalManager.cs`: el clic de ratón configura el modo pero no empieza la partida. Hecho cuando el clic entra igual que `Enter`.
- [ ] Cámara y campo (`MainScene`): con ortográfica 5 y palas en x = ±8, en 16:10 las palas quedan en el borde y en 4:3 fuera de pantalla. Hecho cuando el campo se ve entero en 4:3, 16:10, 16:9 y 21:9.
- [ ] Palas y obstáculos móviles: se mueven por `transform` sin `Rigidbody2D`. Hecho cuando usan cuerpos cinemáticos movidos en `FixedUpdate` y la pelota no los atraviesa.
- [ ] No se puede volver de la partida al menú. Hecho cuando se puede cambiar de modo sin cerrar el juego.

### Arquitectura del código

- [ ] Palas: `PalaController` e `IAController` duplican movimiento y límites. Separar un componente que mueve la pala de dos fuentes de entrada (humano e IA).
- [ ] Modos de juego: sustituir el `switch` con números de `SeleccionarModo` y la clase estática `GameSettings` por datos por modo (ScriptableObject) con el texto del botón, las palas y los equipos.
- [ ] `MenuPrincipalManager`: separar cursor, entrada y carga de escena; usar la acción `Submit` de la interfaz en vez de leer teclado y mando a mano (hoy `onClick` se invoca dos veces); proteger las referencias nulas.
- [ ] `GameManager`: cambiar los dos booleanos por un estado de partida y sacar la lectura de entrada y el marcador a clases propias.
- [ ] `PelotaController`: sacar sonido y sacudida a quien escuche eventos de la pelota; dejar una sola detección de gol (hoy está en `Porteria` y en la pelota).
- [ ] Constantes repetidas y números sueltos (límites, ángulos, sacudida, volúmenes): llevarlos a campos serializados o a un ScriptableObject de ajustes.
- [ ] `CameraShake`: sacudir alrededor de la posición original, no de (0, 0).
- [ ] Espacios de nombres, `.asmdef` y primeros tests (puntuación, fin de partida, modos).

### Escenas e interfaz

- [ ] `MainScene`: centrar `Win`, `Restart` y `Start` (están desplazados en x) y colocar los dos marcadores en simetría.
- [ ] Canvas de las dos escenas: escala solo por ancho (`Match = 0`). Revisar y ajustar para que nada se corte en otros formatos.
- [ ] Textos: unificar «1IA», «2 IA» y «2IA»; cambiar «SPACE» por «ESPACIO»; indicar también los botones del mando.
- [ ] `Pelota.prefab`: activar `Interpolate`, quitar el `AudioSource` sin uso y dejar la posición a cero.

### Organización del proyecto

- [ ] `Assets/`: agrupar el contenido propio en `Assets/_Project/` con `Scripts` por funcionalidad, y mover `DefaultVolumeProfile` y `UniversalRenderPipelineGlobalSettings` a `Settings/` (desde el editor, para conservar los `.meta`).
- [ ] Quitar lo sobrante: `InputSystem_Actions.inputactions` (plantilla) si nada lo usa, `Settings/Scenes` y los paquetes que no se usan (Visual Scripting, Timeline, Multiplayer Center, Collab).
- [ ] Ajustes de compilación: `companyName` sigue en `DefaultCompany` y no hay icono.
- [ ] Añadir `.gitattributes` y `.editorconfig`.
- [ ] Elegir licencia: el repositorio es público y no tiene ninguna.

### Integración continua

- [ ] Flujo de GitHub Actions que compile y pase tests solo en ramas `release/**` o lanzado a mano. Necesita la licencia de Unity como secreto del repositorio.

## Pruebas

- [ ] Modos con 2 o más humanos en un teclado: cada par (`W`/`S`, `↑`/`↓`, `T`/`G`, `O`/`L`) mueve su pala.
- [ ] Modos con 2 o más humanos con mandos: cada mando mueve solo una pala.
- [ ] Partida completa contra la IA hasta 10 puntos, reinicio y segunda partida.
- [ ] Compilación para Windows: menú, partida, sonido y salida funcionan fuera del editor.
