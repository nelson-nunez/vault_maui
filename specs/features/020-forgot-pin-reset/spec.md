# 020 — Olvido del PIN y restablecimiento

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 004, 019

## Problema y objetivo

Quien olvida el PIN, o tiene el verificador dañado, queda sin acceso. No hay recuperación: la única salida es restablecer Vault, borrando todo.

## Alcance

**Dentro**
- Enlace en la pantalla de bloqueo, doble confirmación y restablecimiento.

**Fuera de alcance**
- Recuperar el PIN o los archivos, preguntas de recuperación y copia de seguridad previa.

## Reglas y validaciones

- **RN-01**: «¿Olvidaste el PIN?» está en los estados bloqueado, esperando y verificador no disponible.
- **RN-02**: restablecer exige dos confirmaciones consecutivas; cancelar cualquiera no cambia nada.
- **RN-03**: la segunda confirmación indica cuántos archivos se perderán, incluida la Papelera; si el índice no se puede leer, usa el texto sin recuento.
- **RN-04**: se borran índice, archivos (huérfanos incluidos), miniaturas y temporales.
- **RN-05**: se borran verificador, contadores y esperas, registro de intrusiones (incluidos los apartados) y preferencias de biometría, bloqueo, capturas, originales y retención.
- **RN-06**: se conservan idioma, tema, color e icono.
- **RN-07**: no se toca nada fuera del almacenamiento de la app.
- **RN-08**: el verificador se borra en último lugar.
- **RN-09**: un restablecimiento confirmado e interrumpido se reanuda al arrancar, antes de permitir cualquier acceso.
- **RN-10**: si algo no se puede borrar, no se pasa a crear el PIN; se muestra el error y se puede reintentar.
- **RN-11**: al terminar se vuelve a la creación del PIN.
- **RN-12**: un restablecimiento no se puede cancelar una vez iniciado.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Enlace | ¿Olvidaste el PIN? | Forgot your PIN? |
| 1.ª confirmación | El PIN no se puede recuperar. La única opción es restablecer Vault. | Your PIN can't be recovered. The only option is to reset Vault. |
| Botones 1 | Continuar · Cancelar | Continue · Cancel |
| 2.ª confirmación | Se borrarán para siempre todos los archivos ocultos ({N}), las carpetas, la Papelera, el registro de intrusiones y los ajustes de protección. No se puede deshacer. | All hidden files ({N}), folders, the trash, the intrusion log and protection settings will be deleted forever. This can't be undone. |
| 2.ª sin recuento | Se borrarán para siempre todos los archivos ocultos, las carpetas, la Papelera, el registro de intrusiones y los ajustes de protección. No se puede deshacer. | All hidden files, folders, the trash, the intrusion log and protection settings will be deleted forever. This can't be undone. |
| Botones 2 | Borrar todo · Cancelar | Delete everything · Cancel |
| Progreso | Restableciendo… | Resetting… |
| Error | No se pudo completar el restablecimiento. · Reintentar | The reset couldn't be completed. · Retry |

## Seguridad y datos

Destrucción total por acción explícita y doblemente confirmada (constitución §5). Quien tenga acceso al dispositivo puede destruir los datos desde esta pantalla, no verlos.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado cada estado de RN-01, entonces el enlace está disponible. (RN-01)
- [ ] **CA-02** (test): Dada una cancelación en la 1.ª o 2.ª confirmación, entonces todos los almacenes quedan idénticos. (RN-02)
- [ ] **CA-03** (test): Dados 3 archivos activos y 2 en la Papelera, entonces N = 5; con índice ilegible se usa el texto sin recuento. (RN-03)
- [ ] **CA-04** (test): Dado un vault con archivos, huérfanos, miniaturas, temporales y ajustes, cuando se restablece, entonces se cumplen RN-04 a RN-06 y el estado es «sin PIN». (RN-04, 05, 06, 11)
- [ ] **CA-05** (test): Dado un archivo fuera del almacenamiento de la app, tras restablecer sigue intacto. (RN-07)
- [ ] **CA-06** (test): Dada una interrupción en cada paso, cuando se recrea la app, entonces no permite entrar ni crear PIN hasta completar el borrado, y el verificador se borra al final. (RN-08, 09)
- [ ] **CA-07** (test): Dado un archivo que no se puede borrar, entonces hay error, no se crea PIN y al reintentar sin fallo se completa. (RN-10)
- [ ] **CA-08** (test): Dado un restablecimiento en curso, cuando llega un bloqueo o una cancelación, entonces continúa. (RN-12)
- [ ] **CA-09** (manual, Android y Windows): Dado el bloqueo, cuando se restablece en los dos idiomas, entonces se ven los textos y se puede crear un PIN nuevo con el vault vacío.

## Preguntas abiertas

- Se propone conservar idioma, tema, color e icono, y borrar el registro de intrusiones.
