# 005 — Bloqueo automático

- **Estado**: Aprobada
- **Fecha**: 2026-12-03
- **Depende de**: 004

## Problema y objetivo

Una sesión abierta deja el contenido expuesto si el usuario se va. La app se bloquea sola según el segundo plano, la pantalla, la sesión del sistema y la inactividad.

## Alcance

**Dentro**
- Política de bloqueo, excepción para diálogos del sistema y almacenamiento de los tiempos.

**Fuera de alcance**
- Interfaz de configuración (019) y botón de bloqueo manual.

## Reglas y validaciones

- **RN-01**: en Android, apagar la pantalla bloquea de inmediato.
- **RN-02**: en Windows, bloquear la sesión del sistema bloquea de inmediato.
- **RN-03**: los bloqueos de RN-01 y RN-02 no son configurables.
- **RN-04**: el retardo de segundo plano es inmediato (por defecto), 30 s, 1 min o 5 min. En Windows, segundo plano significa ventana minimizada o sin foco porque otra ventana pasó a primer plano.
- **RN-05**: al volver de segundo plano, si transcurrió el retardo o más, la app se bloquea antes de mostrar contenido.
- **RN-06**: sin interacción (toque, clic o tecla) durante el tiempo de inactividad, la app se bloquea. Valores: 1, 5 (por defecto) o 15 min.
- **RN-07**: la reproducción de video y las operaciones con barra de progreso cuentan como actividad.
- **RN-08**: un selector o diálogo del sistema abierto por la app no cuenta como segundo plano.
- **RN-09**: con ese diálogo abierto siguen vigentes los bloqueos por pantalla, sesión del sistema e inactividad.
- **RN-10**: si hubo bloqueo con un diálogo abierto, su resultado se descarta.
- **RN-11**: la excepción de RN-08 termina cuando el diálogo se cierra, con resultado, cancelación o error.
- **RN-12**: bloquear termina la sesión, cierra las pantallas con contenido y descarta los datos cargados.
- **RN-13**: bloquear cancela las operaciones en curso sin perder datos.
- **RN-14**: tras bloquear se pide siempre el PIN (o biometría, desde 008) y se entra por la pantalla principal.
- **RN-15**: los tiempos persisten; un valor desconocido se lee como el valor por defecto.

## Pantallas

- Sin pantallas ni textos nuevos. Al bloquear se muestra la pantalla de bloqueo de 004.

## Seguridad y datos

Preferencias de tiempos, sin datos sensibles. Aplica la constitución §4.

## Criterios de aceptación

Los `test` usan `TimeProvider` y fuentes de eventos falsas.

- [ ] **CA-01** (test): Dada una sesión abierta con retardo de 5 min, cuando llega «pantalla apagada» o «sesión del sistema bloqueada», entonces se bloquea al instante. (RN-01, 02, 03)
- [ ] **CA-02** (test): Dado el retardo inmediato, cuando se vuelve tras 0 s, entonces está bloqueada. (RN-04, 05)
- [ ] **CA-03** (test): Dado cada retardo de 30 s, 1 y 5 min, cuando se vuelve 1 s antes, entonces sigue abierta; al valor exacto, está bloqueada. (RN-04, 05)
- [ ] **CA-04** (test): Dada una inactividad de 5 min, cuando pasan 4:59, entonces sigue abierta; a los 5:00 se bloquea. Una interacción reinicia la cuenta. (RN-06)
- [ ] **CA-05** (test): Dada una operación o reproducción activa durante 30 min sin interacción, entonces sigue abierta; al terminar empieza la cuenta. (RN-07)
- [ ] **CA-06** (test): Dado un diálogo del sistema registrado y retardo inmediato, cuando la app pasa a segundo plano y vuelve antes de 5 min, entonces sigue abierta. (RN-08)
- [ ] **CA-07** (test): Dado un diálogo abierto, cuando se apaga la pantalla o vence la inactividad, entonces se bloquea y el resultado posterior se descarta. (RN-09, 10)
- [ ] **CA-08** (test): Dado un diálogo cerrado por resultado, cancelación o excepción, cuando la app pasa a segundo plano, entonces se aplica el retardo. (RN-11)
- [ ] **CA-09** (test): Dada una operación en curso, cuando se bloquea, entonces recibe cancelación, la sesión termina y la ruta es la de bloqueo; al desbloquear, la principal. (RN-12, 13, 14)
- [ ] **CA-10** (test): Dados tiempos guardados o desconocidos, cuando se recrea el servicio, entonces devuelve los guardados o los valores por defecto. (RN-15)
- [ ] **CA-11** (manual, Android): Dada la app abierta, cuando se apaga la pantalla, o se va al inicio y se vuelve, entonces pide el PIN y las recientes no devuelven a contenido. (RN-01, 05)
- [ ] **CA-12** (manual, Windows): Dada la app abierta, cuando se usa Win+L, se minimiza o se cambia a otra ventana sin minimizar, entonces pide el PIN al volver con el retardo inmediato; abrir un selector de archivos de la app no bloquea. (RN-02, 04, 08)

## Preguntas abiertas

- Ninguna. Resueltas por el usuario el 2026-12-07:
  - Inactividad: 1, 5 (por defecto) o 15 min.
  - Windows: perder el foco frente a otra ventana cuenta como segundo plano (RN-04).

## Riesgos para el plan

- Windows: distinguir la pérdida de foco frente a otra ventana de la causada por un diálogo o selector propio de la app (RN-08).
- Detectar el bloqueo de sesión en Windows y la pantalla apagada en Android.
- Un diálogo del sistema abandonado (salir a otra app desde él) solo queda cubierto por la pantalla y la inactividad.
