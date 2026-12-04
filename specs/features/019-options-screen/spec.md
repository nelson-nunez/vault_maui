# 019 — Pantalla Opciones

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 005, 006, 007, 008, 011, 014

## Problema y objetivo

Los ajustes de protección ya existen pero no se pueden cambiar. Se sustituye la pantalla provisional «Opciones» e incluye el aviso de los límites de la ocultación.

## Alcance

**Dentro**
- Biometría, cambio de PIN, tiempos de bloqueo, capturas, originales, retención, registro y «Acerca de».

**Fuera de alcance**
- Apariencia e idioma (017), restablecimiento (020) y copia de seguridad.

## Reglas y validaciones

- **RN-01**: el interruptor de biometría se muestra solo si está disponible; activarlo exige una verificación correcta.
- **RN-02**: cambiar el PIN exige el actual.
- **RN-03**: un PIN actual erróneo cuenta para las esperas (004) y se registra (007).
- **RN-04**: el PIN nuevo cumple 004: de 4 a 8 dígitos y confirmación.
- **RN-05**: si guardar el PIN nuevo falla o se cancela el cambio, el anterior sigue vigente.
- **RN-06**: se eligen el retardo de segundo plano (inmediato, 30 s, 1 min, 5 min) y la inactividad (1, 5, 15 min).
- **RN-07**: se activa o desactiva el bloqueo de capturas; en Windows se muestra la limitación de 006.
- **RN-08**: se activa o desactiva «Eliminar originales al importar».
- **RN-09**: se elige la retención de la Papelera: 7, 30, 90 días o nunca.
- **RN-10**: acortar la retención cuando quedarían elementos vencidos exige confirmación; se purgan en la siguiente apertura.
- **RN-11**: se accede al registro de intrusiones.
- **RN-12**: cada ajuste se aplica y guarda al instante; si falla, vuelve al valor anterior y se muestra un error.
- **RN-13**: «Acerca de» muestra la versión de la app y el aviso literal.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Título | Opciones | Options |
| Biometría | Desbloquear con biometría | Unlock with biometrics |
| PIN | Cambiar PIN · PIN actual · PIN nuevo | Change PIN · Current PIN · New PIN |
| PIN cambiado | PIN cambiado. | PIN changed. |
| Bloqueo | Bloquear en segundo plano · Bloquear por inactividad · Inmediato | Lock in background · Lock when idle · Immediately |
| Capturas | Bloquear capturas de pantalla | Block screenshots |
| Originales | Eliminar originales al importar | Delete originals after import |
| Retención | Vaciar la Papelera tras · {D} días · Nunca | Empty trash after · {D} days · Never |
| Confirmar | {N} archivos de la Papelera se eliminarán la próxima vez que abras la app. ¿Continuar? | {N} files in the trash will be deleted the next time you open the app. Continue? |
| Botones | Continuar · Cancelar | Continue · Cancel |
| Registro | Registro de intrusiones | Intrusion log |
| Acerca de | Acerca de · Versión {v} | About · Version {v} |
| Aviso | Vault oculta tus archivos, pero no están cifrados. Ayuda frente a miradas casuales en la galería o el explorador de archivos. No protege frente a acceso root o de administrador, acceso físico con herramientas ni análisis forense. En Windows tampoco frente a otros programas o personas que usen tu misma cuenta. Si desinstalas la app o borras sus datos, perderás los archivos ocultos. | Vault hides your files, but they are not encrypted. It helps against casual looks in your gallery or file explorer. It doesn't protect against root or administrator access, physical access with tools, or forensic analysis. On Windows, it doesn't protect against other programs or people using your account either. If you uninstall the app or clear its data, you will lose your hidden files. |
| Error | No se pudo guardar el cambio. | The change couldn't be saved. |

- Errores y esperas del cambio de PIN: los textos de 004.

## Seguridad y datos

Cambia el verificador y preferencias de protección. El PIN no va a logs. El aviso es la única clave exceptuada en 002 (vocabulario).

## Criterios de aceptación

- [ ] **CA-01** (test): Dada biometría no disponible, no hay interruptor; disponible y con verificación fallida o cancelada, sigue desactivado. (RN-01)
- [ ] **CA-02** (test): Dado un PIN actual erróneo, entonces no cambia y suma al contador y al registro; al 5.º hay espera. (RN-02, 03)
- [ ] **CA-03** (test): Dado el actual correcto, nuevos de 3 o 9 dígitos o sin coincidir se rechazan; con uno válido, el nuevo abre y el anterior no. (RN-04)
- [ ] **CA-04** (test): Dado un fallo al guardar o una cancelación, entonces el PIN anterior abre. (RN-05)
- [ ] **CA-05** (test): Dado cada tiempo, capturas, originales y retención, cuando se elige, entonces se aplica y persiste; si falla, vuelve al anterior con error. (RN-06, 07, 08, 09, 12)
- [ ] **CA-06** (test): Dado un elemento de 10 días, cuando se pasa de 30 a 7, entonces se pide confirmación; al cancelar sigue 30; no se borra nada en el momento. (RN-10)
- [ ] **CA-07** (test): Dada la opción de registro, cuando se pulsa, entonces se navega al listado. (RN-11)
- [ ] **CA-08** (test): Dados los `.resx`, entonces el aviso coincide con la tabla en los dos idiomas y se expone la versión. (RN-13)
- [ ] **CA-09** (manual, Android y Windows): Dada la pantalla, cuando se recorren todos los ajustes en los dos idiomas, entonces tienen efecto real, se ve la versión y en Windows la limitación de capturas. (RN-07, 12, 13)

## Preguntas abiertas

- Redacción del aviso de «Acerca de»: es una propuesta.
