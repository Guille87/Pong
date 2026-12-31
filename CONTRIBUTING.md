# Cómo contribuir

`main` está protegida: todo entra mediante pull request.

1. Abre un issue con la plantilla que corresponda.
2. Crea una rama desde `main`: `feat/…`, `fix/…`, `docs/…` o `chore/…`.
3. Haz commits en español con el formato `tipo: descripción`.
4. Comprueba el cambio en el editor de Unity.
5. Abre el pull request y rellena la plantilla.

## Código

- `/// <summary>` en clases, métodos públicos, propiedades y sistemas importantes; con `<param>` y `<returns>` cuando los haya. No hace falta en cada variable ni en lo evidente.
- Los campos `[SerializeField]` llevan `[Tooltip]`, `[Header]` para agruparlos y `[Min]` o `[Range]` si hay valores que no tienen sentido.
- Al cambiar el comportamiento, se actualiza su texto. Al renombrar un campo serializado, `[FormerlySerializedAs]`.

El código del juego va en el espacio de nombres `Pong` (ensamblado `Pong`) y los tests en `Pong.Tests`.

## Tests

Están en `Assets/_Project/Tests`. Antes de abrir un PR, lánzalos en **Window > General > Test Runner** (**Run All** en las pestañas **EditMode** y **PlayMode**). Un cambio en la puntuación, los modos de juego o el flujo de la partida debe actualizar sus tests.

## Versiones

[Versionado Semántico](https://semver.org/lang/es/). Mientras sea 0.x, una función nueva sube el segundo número (0.7.0) y una corrección el tercero (0.6.1). La versión se cambia en **Edit > Project Settings > Player > Version** y en el [historial de cambios](CHANGELOG.md).

## Integración continua

El flujo «Tests» (`.github/workflows/tests.yml`) pasa las pruebas EditMode y PlayMode. Solo se ejecuta en ramas `release/**` o a mano, desde **Actions > Tests > Run workflow**.

Necesita tres secretos del repositorio (**Settings > Secrets and variables > Actions**): `UNITY_LICENSE` (contenido del archivo `.ulf`), `UNITY_EMAIL` y `UNITY_PASSWORD`.
