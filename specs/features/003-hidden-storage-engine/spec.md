# 003 — Motor de almacenamiento oculto

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 001, ADR-0001, ADR-0002

## Problema y objetivo

Hace falta ocultar archivos sin riesgo de perder el original. Se crea un servicio sin interfaz, sobre una abstracción del sistema de archivos, que guarda, abre, borra y exporta, con un índice SQLite.

## Alcance

**Dentro**
- Carpeta oculta, índice con esquema v1 y las operaciones ocultar, abrir, borrar y exportar.
- Limpieza al arrancar.

**Fuera de alcance**
- Interfaz, selectores y borrado del original (010, 011, 016).
- Carpetas (009), miniaturas (012), cifrado y recuperación de huérfanos.

## Reglas y validaciones

- **RN-01**: los archivos viven en `.vault/`, dentro del almacenamiento de datos de la app.
- **RN-02**: `.vault/` contiene un archivo `.nomedia`; si falta, se crea.
- **RN-03**: en Windows, `.vault/` tiene el atributo oculto.
- **RN-04**: el nombre en disco es un GUID nuevo de 32 caracteres hexadecimales en minúsculas más `.dat`; no deriva del nombre original.
- **RN-05**: el contenido se copia por flujos, sin transformarlo ni cargarlo entero en memoria.
- **RN-06**: la copia se escribe como `<GUID>.tmp` y pasa a `.dat` solo tras verificar el tamaño.
- **RN-07**: el tamaño escrito iguala los bytes leídos y, si el origen declara tamaño, también ese valor.
- **RN-08**: el registro en el índice es posterior al cambio a `.dat`; el `FileId` se devuelve solo si el registro termina bien.
- **RN-09**: ante fallo o cancelación al ocultar, no queda fila ni copia de esa operación y el original no se toca.
- **RN-10**: un archivo de 0 bytes es válido.
- **RN-11**: abrir un archivo sin fila o sin `.dat` devuelve «no disponible»; la fila no se borra.
- **RN-12**: borrar físicamente elimina el `.dat` y después la fila; si no se puede eliminar el `.dat`, la fila se conserva.
- **RN-13**: exportar usa el nombre y la extensión originales.
- **RN-14**: exportar nunca sobrescribe: ante un nombre ocupado añade « (2)», « (3)»… antes de la extensión.
- **RN-15**: una exportación fallida o cancelada elimina su salida parcial y no cambia el vault.
- **RN-16**: al arrancar se borran los `.tmp` de `.vault/`.
- **RN-17**: al arrancar, los `.dat` sin fila (huérfanos) se conservan y se informa su cantidad.
- **RN-18**: el esquema usa `PRAGMA user_version = 1`; una base con versión mayor que la conocida no se abre ni se modifica.
- **RN-19**: una base ilegible no se sobrescribe ni se recrea.

## Pantallas

- Ninguna.

## Seguridad y datos

Esquema v1, en claro: `FileId`, nombre original (sin extensión), nombre visible (inicialmente igual), extensión, MIME (`application/octet-stream` si se desconoce), tamaño en bytes, fecha de modificación original (UTC, opcional), fecha de importación (UTC), `FolderId` (nulo) y `DeletedUtc` (nulo). Nombres y rutas no se registran en logs (constitución §3).

## Criterios de aceptación

Los `test` usan un sistema de archivos falso y SQLite real en un archivo temporal.

- [ ] **CA-01** (test): Dado un vault vacío, cuando se oculta `foto.jpg`, entonces existen `.vault/.nomedia` y un `.dat` con nombre de 32 hex, los mismos bytes y fila con todos los campos de v1. (RN-01, 02, 04, 05, 08)
- [ ] **CA-02** (test): Dadas dos ocultaciones del mismo origen, cuando terminan, entonces tienen `FileId` distintos. (RN-04)
- [ ] **CA-03** (test): Dado el sistema de archivos falso en modo Windows, cuando se inicializa, entonces se pide el atributo oculto para `.vault/`. (RN-03)
- [ ] **CA-04** (test): Dada una copia más corta que el origen o que el tamaño declarado, cuando se verifica, entonces falla, no hay fila, `.tmp` ni `.dat`, y el original está intacto. (RN-06, 07, 09)
- [ ] **CA-05** (test): Dado un fallo de E/S o de espacio en lectura, escritura, cambio de nombre o registro, cuando se oculta, entonces se cumple RN-09 en cada caso.
- [ ] **CA-06** (test): Dada una cancelación a mitad de copia, cuando se atiende, entonces se cumple RN-09.
- [ ] **CA-07** (test): Dado un origen de 0 bytes, cuando se oculta, entonces se devuelve un `FileId`. (RN-10)
- [ ] **CA-08** (test): Dada una fila sin `.dat` o un `FileId` desconocido, cuando se abre, entonces devuelve «no disponible» y no cambia el índice. (RN-11)
- [ ] **CA-09** (test): Dado un fallo al eliminar el `.dat`, cuando se borra, entonces la fila sigue; sin fallo, desaparecen ambos. (RN-12)
- [ ] **CA-10** (test): Dado un destino con `foto.jpg`, cuando se exporta otro `foto.jpg`, entonces se crea `foto (2).jpg` y el anterior no cambia. (RN-13, 14)
- [ ] **CA-11** (test): Dado un fallo o cancelación al exportar, cuando se atiende, entonces no queda salida parcial. (RN-15)
- [ ] **CA-12** (test): Dados un `.tmp`, un huérfano y un archivo indexado, cuando se arranca, entonces solo se borra el `.tmp` y se informa 1 huérfano. (RN-16, 17)
- [ ] **CA-13** (test): Dada una base nueva, cuando se crea, entonces `user_version` es 1. (RN-18)
- [ ] **CA-14** (test): Dada una base de versión 99 o con bytes corruptos, cuando se abre, entonces se devuelve error y el archivo queda idéntico. (RN-18, 19)
- [ ] **CA-15** (manual, Windows): Dada la app arrancada, cuando se mira la carpeta de datos, entonces `.vault` tiene atributo oculto. (RN-03)

## Preguntas abiertas

- Ninguna.

## Riesgos para el plan

- Ruta de datos en Windows sin empaquetar.
- Orígenes sin tamaño declarado (algunos proveedores de Android).
