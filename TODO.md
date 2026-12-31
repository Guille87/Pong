# TODO

Solo lo abierto. Cuando una tarea se termina y se prueba, se borra de aquí.

## En proceso / siguiente

## Por hacer

### Arquitectura del código

- [ ] Constantes repetidas y números sueltos (límites, ángulos, sacudida, volúmenes): llevarlos a campos serializados o a un ScriptableObject de ajustes.
- [ ] `CameraShake`: sacudir alrededor de la posición original, no de (0, 0).
- [ ] Tests PlayMode del flujo de la partida (saque, gol, reinicio), que ahora solo se prueba a mano.

### Escenas e interfaz

- [ ] `MainScene`: centrar `Win`, `Restart` y `Start` (están desplazados en x) y colocar los dos marcadores en simetría.
- [ ] Textos: unificar «1IA», «2 IA» y «2IA»; cambiar «SPACE» por «ESPACIO»; indicar también los botones del mando.

### Organización del proyecto

- [ ] Quitar los paquetes que no se usan (Visual Scripting, Timeline, Multiplayer Center, Collab).

### Integración continua

- [ ] Flujo de GitHub Actions que compile y pase tests solo en ramas `release/**` o lanzado a mano. Necesita la licencia de Unity como secreto del repositorio.

## Pruebas

- [ ] Pelota: oír los rebotes y el gol, y ver la sacudida al golpear un obstáculo y al marcar.
- [ ] Con ratón y mando reales: entrar en cada modo desde el menú, volver con `Esc`/Start y salir desde el menú.
- [ ] Obstáculos móviles: jugar una partida y comprobar que los rebotes se sienten bien.
- [ ] Modos con 2 o más humanos en un teclado: cada par (`W`/`S`, `↑`/`↓`, `T`/`G`, `O`/`L`) mueve su pala.
- [ ] Modos con 2 o más humanos con mandos: cada mando mueve solo una pala.
- [ ] Partida completa contra la IA hasta 10 puntos, reinicio y segunda partida.
- [ ] Compilación para Windows: comprobar que el sonido se oye fuera del editor.
