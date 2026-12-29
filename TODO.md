# TODO

Solo lo abierto. Cuando una tarea se termina y se prueba, se borra de aquí.

## En proceso / siguiente

- [ ] Menú (`MenuPrincipal.unity`): el botón «2 Jugadores vs 2IA» configura 2 jugadores contra 1 sola IA (modo 5). Decidir si se corrige el texto o el modo; hecho cuando las palas en pantalla coinciden con el texto.

## Por hacer

### Partida

- [ ] Mensaje de victoria (`UIManager.cs`): en el modo 5 anuncia «JUGADOR 2 Y 4 GANAN» aunque no existe el jugador 4. Hecho cuando solo nombra a quienes juegan.
- [ ] No se puede volver de la partida al menú, solo salir del juego. Hecho cuando se puede cambiar de modo sin cerrarlo.

### Interfaz y controles

- [ ] Menú (`MenuPrincipalManager.cs`): al hacer clic con el ratón en un botón se configura el modo pero no empieza la partida. Hecho cuando el clic entra en la partida igual que `Enter`.
- [ ] Textos de la partida: solo mencionan teclado (`SPACE` y `R`). Hecho cuando indican también los botones del mando.

## Pruebas

- [ ] Modos con 2 o más humanos en un mismo teclado: cada par de teclas (`W`/`S`, `↑`/`↓`, `T`/`G`, `O`/`L`) mueve su pala.
- [ ] Modos con 2 o más humanos con mandos: cada mando mueve solo una pala (las cuatro palas usan la cruceta).
- [ ] Partida completa contra la IA hasta 10 puntos, reinicio y segunda partida.
- [ ] Compilación para Windows: menú, partida, sonido y salida funcionan fuera del editor.
