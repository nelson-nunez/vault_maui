# 014 — Papelera

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 012

## Problema y objetivo

Borrar por error no debe perder archivos de inmediato. Los eliminados van a una Papelera desde la que se restauran o destruyen.

## Alcance

**Dentro**
- Eliminar desde carpetas, pantalla de Papelera, restaurar, eliminar definitivamente, vaciar y purga.

**Fuera de alcance**
- El selector de retención (019), ver archivos desde la Papelera y recuperar carpetas vacías.

## Reglas y validaciones

- **RN-01**: «Eliminar» en una selección marca `DeletedUtc` y guarda la carpeta de origen, sin confirmación y sin tocar el disco.
- **RN-02**: la Papelera lista los eliminados por fecha de borrado descendente, con carpeta de origen y fecha.
- **RN-03**: restaurar devuelve el archivo a su carpeta de origen, aunque haya cambiado de nombre.
- **RN-04**: si la carpeta de origen ya no existe, se usa una con el mismo nombre (sin distinguir mayúsculas) o se crea.
- **RN-05**: al restaurar, un nombre visible repetido recibe « (2)», « (3)»…, sin superar 100 caracteres.
- **RN-06**: eliminar definitivamente borra archivo, miniatura y fila, previa confirmación.
- **RN-07**: «Vaciar» elimina definitivamente todo lo de la Papelera, previa confirmación.
- **RN-08**: si un elemento no se puede borrar, se conserva en la Papelera, se continúa con el resto y se informa.
- **RN-09**: la retención es 7, 30 (por defecto), 90 días o nunca, y persiste; un valor ilegible se lee como «nunca».
- **RN-10**: tras el primer desbloqueo de cada ejecución se purgan los elementos con antigüedad igual o mayor que la retención.
- **RN-11**: la Papelera muestra la retención vigente.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Título | Papelera | Trash |
| Acciones | Eliminar · Restaurar · Eliminar definitivamente · Vaciar | Delete · Restore · Delete permanently · Empty trash |
| Retención | Los archivos se eliminan definitivamente a los {D} días. | Files are permanently deleted after {D} days. |
| Sin retención | Los archivos se conservan hasta que los elimines. | Files are kept until you delete them. |
| Confirmar | ¿Eliminar definitivamente {N} archivos? No se puede deshacer. | Permanently delete {N} files? This can't be undone. |
| Confirmar vaciar | ¿Vaciar la Papelera? Se eliminarán {N} archivos. No se puede deshacer. | Empty the trash? {N} files will be deleted. This can't be undone. |
| Botones | Eliminar · Cancelar | Delete · Cancel |
| Vacía | La Papelera está vacía. | The trash is empty. |
| Fallos | {K} archivos no se pudieron eliminar. | {K} files couldn't be deleted. |
| Error | No se pudo cargar la Papelera. · Reintentar | The trash couldn't be loaded. · Retry |

- Lista con selección múltiple: miniatura, nombre, carpeta de origen y fecha. «Vaciar» está desactivado si está vacía.

## Seguridad y datos

Usa los campos del esquema v2. La purga es destrucción por un ajuste visible (constitución §5). Cambiar el reloj del sistema afecta a la antigüedad.

## Criterios de aceptación

- [ ] **CA-01** (test): Dada una selección, cuando se elimina, entonces cada archivo tiene `DeletedUtc` y origen, y los `.dat` siguen. (RN-01)
- [ ] **CA-02** (test): Dados varios eliminados, entonces se listan en orden descendente con origen y fecha. (RN-02)
- [ ] **CA-03** (test): Dada una carpeta de origen renombrada, eliminada con otra homónima, o eliminada sin ella, cuando se restaura, entonces va a la misma, a la homónima o a una nueva. (RN-03, 04)
- [ ] **CA-04** (test): Dado un nombre ocupado, cuando se restaura, entonces recibe « (2)» y no supera 100 caracteres. (RN-05)
- [ ] **CA-05** (test): Dada cada confirmación, cuando se cancela, nada cambia; al confirmar, desaparecen archivo, miniatura y fila de lo indicado. (RN-06, 07)
- [ ] **CA-06** (test): Dado un fallo en 1 de 3, entonces se borran 2, queda 1 y K = 1. (RN-08)
- [ ] **CA-07** (test): Dado un almacén vacío o con valor ilegible, entonces la retención es 30 o «nunca» respectivamente; el valor elegido persiste. (RN-09)
- [ ] **CA-08** (test): Dada una retención de 30 y reloj falso, cuando se desbloquea, entonces se purga lo de 30 días exactos y no lo de 29 días y 23 h; con «nunca», nada; sin desbloqueo, nada. (RN-10)
- [ ] **CA-09** (test): Dadas retención 7 y «nunca», entonces se expone el texto correspondiente. (RN-11)
- [ ] **CA-10** (manual, Android y Windows): Dada la Papelera, cuando se recorren vacía, lista, restaurar, eliminar y vaciar en los dos idiomas, entonces se comporta como se describe.

## Preguntas abiertas

- «Eliminar» hacia la Papelera: se propone sin confirmación, porque es reversible.
- Retención ilegible: se propone «nunca» en vez de 30, para no purgar por un error.
