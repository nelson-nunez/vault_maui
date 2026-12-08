# Tareas — 003 Motor de almacenamiento oculto

Se hacen en orden. Cada tarea deja el proyecto compilando y los tests en verde.

| # | Tarea | Criterios | Verificación | Estado |
|---|---|---|---|---|
| 1 | `VaultFileRecord`, `IVaultIndex` y `VaultIndex` con migración v1, copia previa y rechazo de versión mayor o base ilegible, con tests primero | CA-13, CA-14 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 2 | `IVaultFileSystem`, `PhysicalVaultFileSystem`, `FakeVaultFileSystem`, `VaultPaths` y `InitializeAsync` (carpeta, `.nomedia`, atributo oculto, limpieza de `.tmp`, huérfanos), con tests primero | CA-03, CA-12 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 3 | `HideAsync` con copia por flujos, verificación de tamaño y registro, con tests primero | CA-01, CA-02, CA-07 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 4 | Fallos y cancelación al ocultar: dobles que fallan en lectura, escritura, cambio de nombre y registro, y que cancelan a mitad de copia | CA-04, CA-05, CA-06 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☐ |
| 5 | `OpenAsync` y `DeleteAsync`, con tests primero | CA-08, CA-09 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☐ |
| 6 | `IExportTarget`, `DirectoryExportTarget` y `ExportAsync` con nombres « (n)», fallos y cancelación, con tests primero | CA-10, CA-11 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☐ |
| 7 | Registro en DI, arranque desde `App` y documentos (`architecture.md`, `CLAUDE.md`, `estructura.md`); revisión de paquetes y compilación de los dos targets | CA-15 | Compilar los dos targets; arrancar en Windows y mirar los atributos de `.vault`; arrancar en Android | ☐ |

## Verificaciones manuales

| Fecha | Plataforma | Criterio | Resultado |
|---|---|---|---|
