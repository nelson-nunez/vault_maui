# 012 — Vista de carpeta, orden y renombrado

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 010

## Problema y objetivo

El usuario necesita ver, ordenar, renombrar y seleccionar los archivos de una carpeta.

## Alcance

**Dentro**
- Cuadrícula y lista, miniaturas, orden, renombrado y selección múltiple.

**Fuera de alcance**
- Visor (013), eliminar (014), mover y copiar (015), exportar (016), búsqueda y favoritos.

## Reglas y validaciones

- **RN-01**: la vista es cuadrícula (por defecto) o lista; la elección es global y persiste.
- **RN-02**: se muestran solo los archivos de la carpeta sin `DeletedUtc`.
- **RN-03**: se ordena por nombre visible o fecha de importación, ascendente o descendente; por defecto, fecha descendente. La elección es global y persiste.
- **RN-04**: el orden por nombre usa el idioma activo sin distinguir mayúsculas; los empates se resuelven por fecha de importación descendente y luego `FileId`.
- **RN-05**: fotos y videos tienen miniatura de 256 px como máximo en el lado mayor, sin ampliar ni deformar.
- **RN-06**: las miniaturas se guardan solo en `.vault/` con nombre derivado del `FileId`.
- **RN-07**: si no se puede generar o leer una miniatura, se muestra un icono genérico y el archivo no se altera.
- **RN-08**: borrar físicamente un archivo borra su miniatura.
- **RN-09**: renombrar cambia solo el nombre visible; ni la extensión, ni el nombre original, ni el disco.
- **RN-10**: el nombre visible, sin espacios iniciales ni finales, tiene de 1 a 100 caracteres.
- **RN-11**: el nombre visible no admite `\ / : * ? " < > |`.
- **RN-12**: el nombre visible no puede repetir otro de la carpeta (nombre y extensión, sin distinguir mayúsculas).
- **RN-13**: en modo selección se marcan y desmarcan archivos, se pueden marcar todos y se muestra la cantidad.
- **RN-14**: salir del modo selección o de la carpeta vacía la selección.
- **RN-15**: cambiar de vista o de orden conserva la selección.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Vista | Cuadrícula · Lista | Grid · List |
| Orden | Nombre · Fecha · Ascendente · Descendente | Name · Date · Ascending · Descending |
| Selección | Seleccionar · Seleccionar todo · Cancelar | Select · Select all · Cancel |
| Cantidad | Seleccionados: {N} | Selected: {N} |
| Renombrar | Renombrar · Guardar · Cancelar | Rename · Save · Cancel |
| Longitud | Escribe un nombre de 1 a 100 caracteres. | Enter a name of 1 to 100 characters. |
| Inválido | El nombre no puede contener \ / : * ? " < > \| | The name can't contain \ / : * ? " < > \| |
| Duplicado | Ya existe un archivo con ese nombre. | A file with that name already exists. |
| Vacío | Esta carpeta está vacía. | This folder is empty. |
| Cargando | Cargando… | Loading… |
| Error | No se pudo cargar la carpeta. · Reintentar | The folder couldn't be loaded. · Retry |

- Título: nombre de la carpeta. Al pie, «Importar». La lista muestra nombre, tamaño y fecha.
- Selección: botón «Seleccionar», pulsación larga (Android) o clic derecho (Windows). «Renombrar» está activo con exactamente 1 seleccionado.

## Seguridad y datos

Las miniaturas se guardan sin transformar en la carpeta oculta y se pueden regenerar. Sin cambio de esquema.

## Criterios de aceptación

- [ ] **CA-01** (test): Dadas vista y orden guardados o ausentes, cuando se recrea, entonces se usan los guardados, o cuadrícula y fecha descendente. (RN-01, 03)
- [ ] **CA-02** (test): Dados archivos activos, eliminados y de otra carpeta, entonces solo se listan los activos propios. (RN-02)
- [ ] **CA-03** (test): Dados nombres con distintas mayúsculas y repetidos con distinta extensión o fecha, cuando se aplica cada orden, entonces el resultado cumple RN-03 y RN-04.
- [ ] **CA-04** (test): Dadas imágenes de 4000×2000 y 100×50 con un generador falso, entonces se piden 256×128 y 100×50 y se guardan en `.vault/`. (RN-05, 06)
- [ ] **CA-05** (test): Dado un generador que falla, entonces se indica icono genérico y el `.dat` no cambia. (RN-07)
- [ ] **CA-06** (test): Dado un archivo con miniatura, cuando se borra físicamente, entonces no queda la miniatura. (RN-08)
- [ ] **CA-07** (test): Dado un renombrado válido de 1 o 100 caracteres, entonces cambia solo el nombre visible. (RN-09, 10)
- [ ] **CA-08** (test): Dado un nombre vacío, de 101 caracteres, con cada carácter prohibido o duplicado, entonces se devuelve el error correspondiente sin cambios. (RN-10, 11, 12)
- [ ] **CA-09** (test): Dada una selección, cuando se marca todo, se cambia el orden y se sale, entonces la cantidad es el total, se conserva y queda en 0. (RN-13, 14, 15)
- [ ] **CA-10** (test): Dada una carga pendiente, vacía o con error, entonces el ViewModel expone cada estado y «Reintentar» vuelve a cargar.
- [ ] **CA-11** (manual, Android y Windows): Dada una carpeta con 500 archivos, cuando se desplaza en ambas vistas, entonces la interfaz responde, las miniaturas aparecen progresivamente y los gestos de selección funcionan.

## Preguntas abiertas

- Renombrar a un nombre repetido: se propone error (RN-12), no sufijo automático.

## Riesgos para el plan

- Generar miniaturas de video y de cada formato en cada plataforma, a partir de archivos `.dat`.
