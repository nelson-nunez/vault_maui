# Plan — 003 Motor de almacenamiento oculto

## Enfoque

Tres piezas en `Vault.Core`, sin MAUI:

1. **Sistema de archivos** (`IVaultFileSystem`): operaciones mínimas sobre disco. Implementación real con `System.IO`; doble en memoria con inyección de fallos para los tests.
2. **Índice** (`VaultIndex`): SQLite real con `sqlite-net-pcl`, esquema v1 por migración secuencial y `PRAGMA user_version`.
3. **Motor** (`HiddenStorageService`): orquesta ocultar, abrir, borrar, exportar y arrancar con el orden de pasos de la spec y deshace sus propios pasos ante fallo o cancelación.

La app solo aporta la ruta de datos (`FileSystem.AppDataDirectory`) y llama al arranque. No hay interfaz.

## Cambios

| Proyecto / archivo | Cambio |
|---|---|
| `Vault.Core/Models/VaultFileRecord.cs` | Fila del índice v1 (`[Table("VaultFiles")]`): `FileId` (32 hex, clave), `OriginalName` (sin extensión), `DisplayName`, `Extension` (con punto, puede ser vacía), `MimeType`, `SizeBytes`, `OriginalModifiedUtc?`, `ImportedUtc`, `FolderId?` (texto, nulo), `DeletedUtc?` |
| `Vault.Core/Models/HideSource.cs` | Origen a ocultar: nombre de archivo, MIME opcional, tamaño declarado opcional, fecha de modificación opcional y `Func<CancellationToken, Task<Stream>>` para abrirlo. El motor solo lee de él |
| `Vault.Core/Models/OpenFileResult.cs` | `Available` con `Stream` o `Unavailable` (RN-11) |
| `Vault.Core/Models/StartupReport.cs` | Cantidad de `.tmp` borrados y de huérfanos (RN-16, 17) |
| `Vault.Core/Services/IVaultFileSystem.cs`, `PhysicalVaultFileSystem.cs` | Crear y comprobar directorios, `OpenRead`, `CreateNew`, `Move` sin sobrescribir, `Delete`, `GetLength`, `EnumerateFiles`, `SupportsHiddenAttribute` y `SetHidden`. La real marca oculto solo en Windows (`OperatingSystem.IsWindows()`) |
| `Vault.Core/Services/IExportTarget.cs`, `DirectoryExportTarget.cs` | Destino de exportación: `Exists(name)`, `CreateAsync(name)` sin sobrescribir y `Delete(name)`. La de directorio va sobre `IVaultFileSystem`; la 016 puede añadir otra para el selector de Android |
| `Vault.Core/Services/IVaultIndex.cs`, `VaultIndex.cs` | Abre o crea la base (ver «Datos»), `Insert`, `Find`, `Delete`, `ContainsFileId`. Sin `Task.Run` aquí: el motor lo llama fuera del hilo de UI |
| `Vault.Core/Services/VaultIndexException.cs` | Motivo `NewerVersion` o `Unreadable` (RN-18, 19) |
| `Vault.Core/Services/VaultStorageException.cs` | Fallo de almacenamiento o integridad al ocultar, borrar o exportar (convenciones: excepciones propias). Mensajes sin nombres ni rutas (§3) |
| `Vault.Core/Services/IHiddenStorageService.cs`, `HiddenStorageService.cs` | `InitializeAsync`, `HideAsync`, `OpenAsync`, `DeleteAsync`, `ExportAsync`; fechas con `TimeProvider` |
| `Vault.Core/Services/VaultPaths.cs` | Raíz de datos, `.vault/`, `.nomedia` e `index.db` dentro de `.vault/` |
| `Vault/MauiProgram.cs` | Registra sistema de archivos, índice, motor y `TimeProvider.System` (singleton) con la ruta de `FileSystem.AppDataDirectory` |
| `Vault/App.xaml.cs` | Llama a `InitializeAsync` al crear la ventana, fuera del hilo de UI; registra en el log solo el tipo de error y la cantidad de huérfanos |
| `Vault.Tests/Fakes/FakeVaultFileSystem.cs` | En memoria, con modo Windows y fallos por operación (lectura, escritura, cambio de nombre, borrado) |
| `Vault.Tests/Fakes/FakeHideSource.cs`, `FailingStream.cs`, `FakeExportTarget.cs` | Orígenes con o sin tamaño declarado, que fallan o cancelan a mitad de lectura |
| `Vault.Tests/Fakes/FailingVaultIndex.cs` | Envuelve el índice real y falla al registrar (CA-05) |
| `Vault.Tests/Services/VaultIndexTests.cs` | CA-13, CA-14 y migración con copia previa, sobre archivos temporales |
| `Vault.Tests/Services/HiddenStorageServiceTests.cs` | CA-01 a CA-12 |
| `docs/architecture.md` | Ubicación del índice (`.vault/index.db`) y destino de exportación abstracto |

## Flujos

- **Ocultar**: comprobar cancelación → abrir origen → crear `<guid>.tmp` → copiar por bloques de 80 KB con el token → cerrar → comparar bytes escritos con bytes leídos y, si existe, con el tamaño declarado → mover a `.dat` → registrar fila → devolver `FileId`. Ante cualquier excepción, incluida la cancelación: borrar `.tmp` o `.dat` de esta operación, no insertar (o no haber insertado) la fila, y relanzar. El origen nunca se escribe ni se borra.
- **Abrir**: sin fila o sin `.dat` → `Unavailable`, sin tocar el índice.
- **Borrar**: borrar `.dat` (si ya no existe, se sigue) → borrar fila. Si falla el borrado del `.dat`, la fila queda y se relanza.
- **Exportar**: nombre `OriginalName + Extension`; si existe, `«nombre» (2).ext`, `(3)`… → crear sin sobrescribir → copiar con el token. Ante fallo o cancelación, borrar la salida creada. El vault no cambia.
- **Arrancar**: crear `.vault/` → `.nomedia` si falta → atributo oculto si la plataforma lo admite → abrir el índice → borrar `*.tmp` de `.vault/` → contar `*.dat` sin fila.

## Dependencias nuevas

Ninguna. `sqlite-net-pcl` 1.11.285 ya está en `Vault.Core` (spec 001). Comprobado el 2026-12-07 en una consola aislada con esa versión: lee y escribe `user_version` dentro de una transacción; abrir en solo lectura no cambia el archivo; una base con bytes corruptos lanza `SQLiteException` («file is not a database») y queda idéntica; las conexiones liberan el archivo. Sin paquetes vulnerables. Trae SQLitePCLRaw 3.0.3 y `SourceGear.sqlite3` 3.53.3 con las bibliotecas nativas.

## Datos y seguridad

- **Índice**: `.vault/index.db`, en claro (ADR-0002). Fechas como ticks UTC.
- **Apertura**: si el archivo existe, se abre primero en solo lectura y se lee `user_version`. Si es mayor que 1 → `VaultIndexException(NewerVersion)`; si SQLite falla → `Unreadable`. En ambos casos no se abre en escritura (RN-18, 19). Solo después se abre en lectura y escritura.
- **Migración 0 → 1**: en una transacción, `CREATE TABLE VaultFiles` y `PRAGMA user_version = 1`. Si la base ya existía, antes se copia a `index.db.bak` y la copia se borra al terminar bien (architecture.md). Una base nueva no necesita copia.
- **Nombres en disco**: `Guid.NewGuid().ToString("N")`: 32 hex en minúsculas, sin relación con el nombre original (RN-04, §3).
- **Logs**: el motor no escribe logs; la app registra solo tipos de excepción y cantidades.
- **Constitución**: §2 (sin transformar), §3 (nombres y logs), §5 (original intacto, nada se sobrescribe ni se borra si no se puede leer) y §6 (sin dependencias nuevas).

## Plataformas

- Sin código en `Platforms/`. El atributo oculto usa `File.SetAttributes`, solo si `OperatingSystem.IsWindows()`.
- Windows sin empaquetar: `FileSystem.AppDataDirectory` queda en la carpeta local del usuario (`%LOCALAPPDATA%\…\Data`). CA-15 se comprueba a mano allí.
- Android: la carga de SQLite nativo en el dispositivo se comprueba al arrancar la app; el arranque llama a la apertura del índice.

## Riesgos

- **Doble fallo**: si falla el registro y luego también el borrado del `.dat`, queda un huérfano. El arranque lo conserva y lo cuenta (RN-17); no hay recuperación (fuera de alcance).
- **Orígenes sin tamaño declarado** (algunos proveedores de Android): solo se compara con los bytes leídos (RN-07). Una lectura que el proveedor corta sin error no se detecta; es el límite de verificar por tamaño (ADR-0002).
- **Ruta de datos en Windows sin empaquetar**: se comprueba en CA-15.
- **SQLite nativo en Android**: el paquete nativo cambió a `SourceGear.sqlite3`; si no carga, falla el arranque y se ve en la prueba manual.
- **Base parcialmente corrupta con cabecera válida**: `user_version` se lee bien y el fallo aparece en la primera consulta, como excepción de almacenamiento. No se borra ni se recrea (RN-19).
