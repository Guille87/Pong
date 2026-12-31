# TODO

Solo lo abierto. Cuando una tarea se termina y se prueba, se borra de aquí.

## En proceso / siguiente

## Por hacer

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
- [ ] Textos: unificar «1IA», «2 IA» y «2IA»; cambiar «SPACE» por «ESPACIO»; indicar también los botones del mando.
- [ ] `Pelota.prefab`: quitar el `AudioSource` sin uso y dejar la posición a cero.

### Organización del proyecto

- [ ] `Assets/`: agrupar el contenido propio en `Assets/_Project/` con `Scripts` por funcionalidad, y mover `DefaultVolumeProfile` y `UniversalRenderPipelineGlobalSettings` a `Settings/` (desde el editor, para conservar los `.meta`).
- [ ] Quitar lo sobrante: `InputSystem_Actions.inputactions` (plantilla) si nada lo usa, `Settings/Scenes` y los paquetes que no se usan (Visual Scripting, Timeline, Multiplayer Center, Collab).
- [ ] Añadir `.gitattributes` y `.editorconfig`.

### Integración continua

- [ ] Flujo de GitHub Actions que compile y pase tests solo en ramas `release/**` o lanzado a mano. Necesita la licencia de Unity como secreto del repositorio.

## Pruebas

- [ ] IA: jugar contra ella y comprobar que se mueve con fluidez y que no se ha vuelto ni más fácil ni más difícil.
- [ ] Con ratón y mando reales: entrar en cada modo desde el menú, volver con `Esc`/Start y salir desde el menú.
- [ ] Obstáculos móviles: jugar una partida y comprobar que los rebotes se sienten bien.
- [ ] Modos con 2 o más humanos en un teclado: cada par (`W`/`S`, `↑`/`↓`, `T`/`G`, `O`/`L`) mueve su pala.
- [ ] Modos con 2 o más humanos con mandos: cada mando mueve solo una pala.
- [ ] Partida completa contra la IA hasta 10 puntos, reinicio y segunda partida.
- [ ] Compilación para Windows: comprobar que el sonido se oye fuera del editor.
