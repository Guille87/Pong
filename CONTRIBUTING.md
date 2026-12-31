# Cómo contribuir

`main` está protegida: todo entra mediante pull request.

1. Abre un issue con la plantilla que corresponda.
2. Crea una rama desde `main`: `feat/…`, `fix/…`, `docs/…` o `chore/…`.
3. Haz commits en español con el formato `tipo: descripción`.
4. Comprueba el cambio en el editor de Unity.
5. Abre el pull request y rellena la plantilla.

## Código

- Clases, métodos y funciones en C# llevan `/// <summary>`.
- Los campos `[SerializeField]` llevan `[Tooltip]`, y `[Header]` para agruparlos en el Inspector.
- Se documenta lo nuevo y lo que se toque; al cambiar el comportamiento, se actualiza su texto.

## Versiones

[Versionado Semántico](https://semver.org/lang/es/). Mientras sea 0.x, una función nueva sube el segundo número (0.7.0) y una corrección el tercero (0.6.1). La versión se cambia en **Edit > Project Settings > Player > Version** y en el [historial de cambios](CHANGELOG.md).

## Integración continua

Solo se ejecutará en ramas `release/**` o a mano. Todavía no está configurada.
