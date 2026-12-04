# 009 — Pantalla principal y carpetas

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 003, 004

## Problema y objetivo

El usuario necesita un punto de entrada y organizar sus archivos. Se crean la cuadrícula principal y la gestión de carpetas lógicas.

## Alcance

**Dentro**
- Cuadrícula principal; crear, renombrar y eliminar carpetas; migración del esquema a v2.

**Fuera de alcance**
- Importar (010), contenido de carpetas (012), Papelera (014), Usuario (017), Opciones (019), subcarpetas y reordenar.

## Reglas y validaciones

- **RN-01**: la cuadrícula muestra, en orden fijo, Usuario, Opciones, Papelera y las carpetas por fecha de creación ascendente.
- **RN-02**: Usuario, Opciones y Papelera no se renombran ni eliminan.
- **RN-03**: el nombre de carpeta, sin espacios iniciales ni finales, tiene de 1 a 50 caracteres.
- **RN-04**: el nombre es único sin distinguir mayúsculas; los acentos sí distinguen.
- **RN-05**: renombrar a una variante de mayúsculas del propio nombre está permitido.
- **RN-06**: renombrar no cambia la posición.
- **RN-07**: las carpetas no crean directorios en disco.
- **RN-08**: eliminar una carpeta exige confirmación.
- **RN-09**: al eliminarla, sus archivos se marcan con `DeletedUtc` y conservan la carpeta de origen (identificador y nombre); no se borra nada en disco.
- **RN-10**: la eliminación es una sola transacción.
- **RN-11**: la migración v1 → v2 conserva todas las filas, copia antes la base y, si falla, la deja en v1 sin cambios.
- **RN-12**: el número de archivos de una carpeta incluye solo los que no tienen `DeletedUtc`.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Accesos | Usuario · Opciones · Papelera | User · Options · Trash |
| Crear | Nueva carpeta | New folder |
| Menú | Renombrar · Eliminar | Rename · Delete |
| Botones | Guardar · Cancelar | Save · Cancel |
| Longitud | Escribe un nombre de 1 a 50 caracteres. | Enter a name of 1 to 50 characters. |
| Duplicado | Ya existe una carpeta con ese nombre. | A folder with that name already exists. |
| Confirmar (N > 1) | ¿Eliminar la carpeta «X» y sus N archivos? Los archivos irán a la Papelera. | Delete the folder “X” and its N files? The files will go to the Trash. |
| Confirmar (N = 1) | ¿Eliminar la carpeta «X» y su archivo? El archivo irá a la Papelera. | Delete the folder “X” and its file? The file will go to the Trash. |
| Confirmar (N = 0) | ¿Eliminar la carpeta «X»? | Delete the folder “X”? |
| Vacío | Todavía no tienes carpetas. Crea la primera. | You don't have any folders yet. Create your first one. |
| Error | No se pudo completar la operación. · Reintentar | The operation couldn't be completed. · Retry |

- Principal: cuadrícula, botón «Nueva carpeta» y menú por carpeta (pulsación larga o clic derecho). El estado vacío aparece bajo los tres accesos. Error de carga: mensaje y «Reintentar».
- Usuario, Opciones, Papelera y cada carpeta abren una pantalla provisional con su título.

## Seguridad y datos

Esquema v2: tabla de carpetas (`FolderId`, nombre, `CreatedUtc`) y nombre de carpeta de origen en los archivos eliminados. Los nombres de carpeta no van a logs.

## Criterios de aceptación

- [ ] **CA-01** (test): Dadas las carpetas B y A creadas en ese orden, cuando se carga, entonces el orden es Usuario, Opciones, Papelera, B, A; renombrar B no lo cambia. (RN-01, 06)
- [ ] **CA-02** (test): Dados los tres accesos, cuando se consultan sus acciones, entonces no hay renombrar ni eliminar. (RN-02)
- [ ] **CA-03** (test): Dados nombres de 1 y 50 caracteres, se aceptan; vacío, solo espacios o 51 dan el error de longitud sin cambios. (RN-03)
- [ ] **CA-04** (test): Dada «Viajes», cuando se crea «viajes», entonces hay error de duplicado; «Viájes» se acepta; renombrar «Viajes» a «VIAJES» se acepta. (RN-04, 05)
- [ ] **CA-05** (test): Dada una carpeta creada, cuando se inspecciona el disco falso, entonces no hay directorios nuevos. (RN-07)
- [ ] **CA-06** (test): Dados N = 0, 1 y 3, cuando se pide eliminar, entonces se usa el texto correspondiente; si se cancela, no cambia nada. (RN-08)
- [ ] **CA-07** (test): Dada una carpeta con 3 archivos, cuando se confirma, entonces los 3 tienen `DeletedUtc` y origen, sus `.dat` existen y la carpeta no. (RN-09)
- [ ] **CA-08** (test): Dado un fallo a mitad de la eliminación, entonces carpeta y archivos quedan como antes y se muestra el error. (RN-10)
- [ ] **CA-09** (test): Dada una base v1 con filas, cuando se migra, entonces `user_version` es 2 y se conservan; con fallo inyectado queda en v1 sin cambios. (RN-11)
- [ ] **CA-10** (test): Dada una carpeta con 2 archivos activos y 1 eliminado, entonces su número es 2. (RN-12)
- [ ] **CA-11** (manual, Android y Windows): Dada la pantalla principal, cuando se recorren vacío, creación, menú y navegación en los dos idiomas, entonces se comporta como se describe.

## Preguntas abiertas

- Ninguna.
