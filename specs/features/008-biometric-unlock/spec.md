# 008 — Desbloqueo con biometría

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 004, 005, 007

## Problema y objetivo

Escribir el PIN en cada acceso es incómodo. Se ofrece desbloquear con la biometría de Android o con Windows Hello, sin sustituir nunca al PIN.

## Alcance

**Dentro**
- Detección de soporte, oferta tras crear el PIN, desbloqueo y límite de fallos.

**Fuera de alcance**
- El interruptor (019), usar biometría sin PIN y detectar cambios en las huellas o rostros registrados.

## Reglas y validaciones

- **RN-01**: la biometría se ofrece solo si el dispositivo la soporta y está configurada.
- **RN-02**: está desactivada hasta que el usuario la acepta y completa una verificación correcta.
- **RN-03**: la oferta aparece una sola vez, después de crear el PIN.
- **RN-04**: el PIN sigue disponible siempre en la pantalla de bloqueo.
- **RN-05**: con la biometría activada y disponible, la verificación se pide al mostrar el bloqueo y desde un botón.
- **RN-06**: cancelar no cuenta como fallo ni vuelve a abrir la verificación sola.
- **RN-07**: cada fallo informado por la plataforma se registra (007) y no suma al contador de espera del PIN.
- **RN-08**: tras 5 fallos biométricos consecutivos se exige el PIN; este bloqueo persiste al cerrar la app.
- **RN-09**: un desbloqueo correcto, con PIN o biometría, pone a cero los contadores de fallos.
- **RN-10**: durante una espera del PIN no se ofrece biometría.
- **RN-11**: si deja de estar disponible o la plataforma da error, se desbloquea con PIN y la preferencia se conserva.
- **RN-12**: la verificación cuenta como diálogo del sistema (005).
- **RN-13**: en Android se admite solo biometría, no el patrón ni el PIN del dispositivo.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Oferta | ¿Quieres desbloquear Vault con biometría? Quien pueda usar la biometría de este dispositivo podrá entrar. | Unlock Vault with biometrics? Anyone who can use biometrics on this device will be able to get in. |
| Añadido en Windows | Windows Hello puede permitir también el PIN de Windows. | Windows Hello may also allow your Windows PIN. |
| Botones | Activar · Ahora no | Turn on · Not now |
| Título del sistema | Desbloquear Vault | Unlock Vault |
| Alternativa | Usar PIN | Use PIN |
| Botón | Usar biometría | Use biometrics |
| Límite | Demasiados intentos. Introduce tu PIN. | Too many attempts. Enter your PIN. |
| No disponible | La biometría no está disponible. Introduce tu PIN. | Biometrics isn't available. Enter your PIN. |

## Seguridad y datos

Preferencia de activación y contador de fallos. La app no accede a datos biométricos ni guarda el PIN para usarlo con biometría. En Android se declara solo el permiso de biometría.

## Criterios de aceptación

Los `test` usan un autenticador biométrico falso.

- [ ] **CA-01** (test): Dado soporte ausente o sin configurar, cuando se crea el PIN, entonces no hay oferta ni botón. (RN-01)
- [ ] **CA-02** (test): Dada la oferta, cuando se rechaza, cancela o falla, entonces queda desactivada; con éxito, activada; no se vuelve a ofrecer. (RN-02, 03)
- [ ] **CA-03** (test): Dada la biometría activada, cuando se muestra el bloqueo, entonces se pide una vez, el PIN funciona y al cancelar no se repite ni se registra. (RN-04, 05, 06)
- [ ] **CA-04** (test): Dados 4 fallos, entonces sigue disponible; al 5.º se exige el PIN, también tras recrear el servicio, con 5 registros y contador de PIN en 0. (RN-07, 08)
- [ ] **CA-05** (test): Dados fallos acumulados, cuando se desbloquea con PIN o biometría, entonces ambos contadores quedan en 0. (RN-09)
- [ ] **CA-06** (test): Dada una espera del PIN, cuando se muestra el bloqueo, entonces no se pide ni se ofrece biometría. (RN-10)
- [ ] **CA-07** (test): Dado un autenticador no disponible o que lanza error, cuando se usa, entonces no hay sesión, se muestra el texto y la preferencia sigue. (RN-11)
- [ ] **CA-08** (test): Dada una verificación en curso con retardo inmediato, cuando la app pierde el primer plano, entonces el resultado se acepta al volver. (RN-12)
- [ ] **CA-09** (manual, Android): Dado un dispositivo con huella, cuando se prueban éxito, fallo, cancelación y 5 fallos, entonces se cumple lo anterior y no se ofrece el patrón del dispositivo. (RN-08, 13)
- [ ] **CA-10** (manual, Windows): Dado Windows Hello configurado y sin configurar, cuando se usa, entonces se ofrece solo en el primer caso y se anota qué fallos informa el sistema. (RN-01, 07)

## Preguntas abiertas

- Se propone aceptar que Windows Hello admita su propio PIN, avisándolo en la oferta.

## Riesgos para el plan

- Windows Hello puede informar solo el resultado final, no cada fallo.
- Soporte biométrico en Android con mínimo API 21.
