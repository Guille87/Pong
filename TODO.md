# TODO

Solo lo abierto. Cuando una tarea se termina y se prueba, se borra de aquí.

## En proceso / siguiente

## Por hacer

### Arquitectura del código


### Escenas e interfaz


### Organización del proyecto

- [ ] Quitar los paquetes que no se usan (Visual Scripting, Timeline, Multiplayer Center, Collab).

### Integración continua

- [ ] Flujo de GitHub Actions que compile y pase tests solo en ramas `release/**` o lanzado a mano. Necesita la licencia de Unity como secreto del repositorio.

## Pruebas

- [ ] Textos: ver centrados los mensajes y marcadores, y comprobar con un mando que el botón inferior (`A`) saca y el superior (`Y`) reinicia.
- [ ] Ajustes: jugar una partida y comprobar que el saque, los rebotes y la sacudida se sienten igual que antes.
- [ ] Con ratón y mando reales: entrar en cada modo desde el menú, volver con `Esc`/Start y salir desde el menú.
- [ ] Obstáculos móviles: jugar una partida y comprobar que los rebotes se sienten bien.
- [ ] Modos con 2 o más humanos en un teclado: cada par (`W`/`S`, `↑`/`↓`, `T`/`G`, `O`/`L`) mueve su pala.
- [ ] Modos con 2 o más humanos con mandos: cada mando mueve solo una pala.
- [ ] Partida completa contra la IA hasta 10 puntos, reinicio y segunda partida.
- [ ] Compilación para Windows: comprobar que el sonido se oye fuera del editor.
