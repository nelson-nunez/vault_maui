# 004 — Creación del PIN y desbloqueo

- **Estado**: Aprobada
- **Fecha**: 2026-12-03
- **Depende de**: 002, 003, ADR-0002

## Problema y objetivo

El contenido no debe ser accesible desde la interfaz sin un PIN. El PIN se crea en la primera ejecución, se pide en cada acceso y los intentos se limitan.

## Alcance

**Dentro**
- Creación y confirmación del PIN, pantalla de bloqueo, verificador, sesión y esperas por intentos.

**Fuera de alcance**
- Cambio de PIN (019), restablecimiento (020), biometría (008), registro de intrusiones (007) y bloqueo automático (005).

## Reglas y validaciones

- **RN-01**: el PIN tiene de 4 a 8 dígitos (`0`–`9`).
- **RN-02**: el PIN se crea solo si las dos entradas coinciden; si no, se vuelve a la primera.
- **RN-03**: solo se guarda en `SecureStorage` un verificador versionado con los parámetros de ADR-0002; el PIN no se persiste.
- **RN-04**: cada creación usa un salt aleatorio nuevo.
- **RN-05**: sin sesión desbloqueada, toda navegación a una pantalla con contenido acaba en la pantalla de bloqueo.
- **RN-06**: la app arranca siempre sin sesión desbloqueada.
- **RN-07**: el 5.º fallo consecutivo inicia una espera de 30 s; el 10.º, de 1 min; el 15.º, de 5 min; el 20.º y cada 5 más, de 15 min.
- **RN-08**: durante la espera no se comprueba ningún PIN.
- **RN-09**: el contador de fallos y el fin de la espera persisten al cerrar la app.
- **RN-10**: un intento se contabiliza de forma persistente antes de mostrar su resultado.
- **RN-11**: retrasar el reloj no deja una espera restante mayor que la duración completa de esa espera.
- **RN-12**: un PIN correcto pone el contador a cero.
- **RN-13**: una entrada de menos de 4 dígitos no se puede enviar ni cuenta como intento.
- **RN-14**: si el verificador falta o no se puede leer y hay datos (filas en el índice, `.dat` o índice ilegible), no se permite crear un PIN ni entrar, y no se modifica nada.
- **RN-15**: si el verificador falta o no se puede leer y no hay datos, se pasa a la creación del PIN.
- **RN-16**: antes de crear el PIN el usuario acepta el aviso de no recuperación y de pérdida al desinstalar.
- **RN-17**: el PIN y el verificador no aparecen en logs ni mensajes de excepción.

## Pantallas

Estados: **sin PIN**, **bloqueado**, **esperando**, **desbloqueado** y **verificador no disponible**.

| Texto | Español | Inglés |
|---|---|---|
| Aviso | No hay forma de recuperar el PIN. Si lo olvidas, o si desinstalas la app o borras sus datos, perderás los archivos ocultos. | There is no way to recover your PIN. If you forget it, or uninstall the app or clear its data, you will lose your hidden files. |
| Aceptar aviso | Entendido | I understand |
| Crear | Crea un PIN de 4 a 8 dígitos | Create a 4 to 8 digit PIN |
| Confirmar | Repite el PIN | Repeat your PIN |
| No coinciden | Los PIN no coinciden. Empieza de nuevo. | The PINs don't match. Start again. |
| Desbloquear | Introduce tu PIN | Enter your PIN |
| Incorrecto | PIN incorrecto. | Incorrect PIN. |
| Espera | Demasiados intentos. Espera {tiempo}. | Too many attempts. Wait {time}. |
| No disponible | No se puede comprobar el PIN. Tus archivos no se han borrado. | The PIN can't be checked. Your files have not been deleted. |
| Error al guardar | No se pudo guardar el PIN. Inténtalo de nuevo. | The PIN couldn't be saved. Try again. |
| Teclas | Borrar · Aceptar | Delete · OK |

- Teclado numérico propio; la entrada se muestra como puntos. En Windows funciona también el teclado físico (dígitos, Retroceso, Intro).
- «Aceptar» está desactivado con menos de 4 dígitos; no se admite un 9.º dígito.
- Esperando: teclado desactivado y cuenta atrás `m:ss`.
- Verificador no disponible: solo el mensaje.
- Desbloqueado: pantalla principal provisional.

## Seguridad y datos

Verificador en `SecureStorage`. Contador y fin de espera persistidos, sin datos sensibles. No cambia el esquema del índice. Limitación: adelantar el reloj del sistema acorta la espera.

## Criterios de aceptación

- [ ] **CA-01** (test): Dados PIN de 4 y de 8 dígitos, cuando se crean y confirman, entonces se aceptan; de 3, 9 o con letras, se rechazan. (RN-01)
- [ ] **CA-02** (test): Dadas dos entradas distintas, cuando se confirman, entonces no se guarda nada y se vuelve a la primera. (RN-02)
- [ ] **CA-03** (test): Dado un PIN creado, cuando se inspeccionan todos los almacenes falsos, entonces solo el de `SecureStorage` tiene el verificador y ninguno contiene el PIN. (RN-03)
- [ ] **CA-04** (test): Dadas dos creaciones del mismo PIN, cuando se comparan, entonces salt y verificador difieren. (RN-04)
- [ ] **CA-05** (test): Dada una sesión no desbloqueada o una app recién creada, cuando se pide una ruta con contenido, entonces se navega al bloqueo. (RN-05, 06)
- [ ] **CA-06** (test): Dado un reloj falso, cuando se acumulan 4, 5, 10, 15, 20 y 25 fallos, entonces las esperas son ninguna, 30 s, 1 min, 5 min, 15 min y 15 min. (RN-07)
- [ ] **CA-07** (test): Dada una espera activa, cuando se introduce el PIN correcto 1 s antes del fin, entonces no se comprueba; al llegar el fin, se acepta y el contador queda en 0. (RN-08, 12)
- [ ] **CA-08** (test): Dados 5 fallos, cuando se recrea el servicio, entonces la espera continúa; el contador se guarda antes de devolver cada resultado. (RN-09, 10)
- [ ] **CA-09** (test): Dada una espera de 30 s, cuando el reloj retrocede 1 hora, entonces quedan como máximo 30 s. (RN-11)
- [ ] **CA-10** (test): Dados 3 dígitos, cuando se intenta enviar, entonces el comando está desactivado y el contador no cambia. (RN-13)
- [ ] **CA-11** (test): Dado un verificador ausente o ilegible con datos, cuando arranca, entonces el estado es «verificador no disponible» y no cambia ningún almacén. (RN-14)
- [ ] **CA-12** (test): Dado un verificador ausente sin datos, cuando arranca, entonces el estado es «sin PIN». (RN-15)
- [ ] **CA-13** (test): Dado el estado «sin PIN», cuando no se ha aceptado el aviso, entonces no se puede guardar un PIN. (RN-16)
- [ ] **CA-14** (test): Dado un fallo al guardar o verificar, cuando se capturan log y excepción, entonces no contienen PIN ni verificador y no hay sesión. (RN-17)
- [ ] **CA-15** (manual, Android y Windows): Dada la app, cuando se recorren los cinco estados en los dos idiomas, entonces se ven los textos de la tabla, el teclado funciona y «atrás» no lleva del bloqueo a contenido.

## Preguntas abiertas

- Ninguna. Resueltas por el usuario el 2026-12-07:
  - Escalada: se sube un escalón cada 5 fallos (RN-07), no en cada fallo posterior al 5.º.
  - El estado «verificador no disponible» no tiene salida hasta la spec 020.

## Riesgos para el plan

- `SecureStorage` en Windows sin empaquetar.
- Duración del hash en dispositivos Android lentos.
