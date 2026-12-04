# 015 — Mover y copiar archivos

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 012

## Problema y objetivo

El usuario necesita reorganizar archivos entre carpetas.

## Alcance

**Dentro**
- Mover y copiar una selección a otra carpeta.

**Fuera de alcance**
- Mover o copiar carpetas, arrastrar y soltar, y deshacer.

## Reglas y validaciones

- **RN-01**: el destino es una carpeta distinta de la actual; se puede crear al elegirlo (reglas de 009).
- **RN-02**: mover cambia solo la carpeta en el índice; conserva `FileId`, fechas y miniatura.
- **RN-03**: mover una selección es una sola transacción.
- **RN-04**: copiar duplica el archivo físico con un `FileId` nuevo, mediante copiar, verificar e indexar (003).
- **RN-05**: la copia conserva nombre original, extensión, MIME, tamaño y fecha de modificación; su fecha de importación es la actual.
- **RN-06**: la copia tiene miniatura propia.
- **RN-07**: un nombre visible repetido en el destino recibe « (2)», « (3)»…, sin superar 100 caracteres.
- **RN-08**: un fallo al copiar un archivo no detiene los demás ni afecta a los orígenes.
- **RN-09**: cancelar o bloquear detiene la copia; se conservan las copias completas y no quedan restos del archivo en curso.
- **RN-10**: cancelar la elección de destino no cambia nada.
- **RN-11**: tras completar la operación termina el modo selección.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Acciones | Mover · Copiar | Move · Copy |
| Destino | Elige una carpeta · Nueva carpeta | Choose a folder · New folder |
| Progreso | Copiando {i} de {total} · Cancelar | Copying {i} of {total} · Cancel |
| Movidos | {N} archivos movidos. | {N} files moved. |
| Copiados | {N} copiados, {M} con error. | {N} copied, {M} failed. |
| Cancelado | Copia cancelada. {N} copiados, {M} con error. | Copy canceled. {N} copied, {M} failed. |
| Error al mover | No se pudieron mover los archivos. | The files couldn't be moved. |

- Elección de destino: carpetas por orden de creación, sin la actual. Sin otras carpetas, muestra solo «Nueva carpeta». Las acciones están desactivadas sin selección.

## Seguridad y datos

Sin cambio de esquema. Copiar ocupa espacio adicional en la carpeta oculta.

## Criterios de aceptación

- [ ] **CA-01** (test): Dada la carpeta actual «A», cuando se pide destino, entonces no aparece «A» y se puede crear otra. (RN-01)
- [ ] **CA-02** (test): Dados 2 archivos, cuando se mueven, entonces cambian de carpeta, conservan `FileId`, fechas y miniatura, y el disco no cambia. (RN-02)
- [ ] **CA-03** (test): Dado un fallo a mitad de mover, entonces ninguno cambió y se muestra el error. (RN-03)
- [ ] **CA-04** (test): Dado un archivo, cuando se copia, entonces hay dos `.dat` iguales con `FileId` distintos, metadatos según RN-05 y miniaturas independientes. (RN-04, 05, 06)
- [ ] **CA-05** (test): Dado un nombre ocupado en el destino, cuando se mueve o copia, entonces recibe « (2)» y no supera 100 caracteres. (RN-07)
- [ ] **CA-06** (test): Dado un fallo de E/S o de espacio en el 2.º de 3, entonces el resumen es 2 / 1, los orígenes siguen intactos y no hay restos. (RN-08)
- [ ] **CA-07** (test): Dada una cancelación o un bloqueo en el 2.º de 3, entonces queda 1 copia, sin `.tmp`. (RN-09)
- [ ] **CA-08** (test): Dada la elección de destino cancelada, nada cambia y la selección sigue; tras completar, la selección está vacía. (RN-10, 11)
- [ ] **CA-09** (manual, Android y Windows): Dada una selección mixta, cuando se mueve y se copia en los dos idiomas, entonces destino, progreso y resumen funcionan.

## Preguntas abiertas

- Fecha de la copia: se propone la actual como fecha de importación.
