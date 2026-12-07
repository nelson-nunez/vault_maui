# Tareas — 002 Preferencias, idioma y tema

Se hacen en orden. Cada tarea deja el proyecto compilando y los tests en verde.

| # | Tarea | Criterios | Verificación | Estado |
|---|---|---|---|---|
| 1 | Modelos, `IPreferencesStore`, `SettingsService` y su doble, con tests primero | CA-01, CA-02, CA-03, CA-04, CA-05, CA-06, CA-07 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 2 | `.resx` en español e inglés, `NeutralLanguage`, `ResourceKeys` y `Localizer`, con tests primero | CA-08, CA-09 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☐ |
| 3 | Paleta en `Colors.xaml` y su test | CA-10 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☐ |
| 4 | `PlaceholderViewModel` con los comandos provisionales y sus tests | CA-07 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☐ |
| 5 | `MauiPreferencesStore`, `AppearanceService`, estilos dinámicos, DI y pantalla provisional localizada | CA-11, CA-12 | Compilar los dos targets; abrir la app y pulsar los tres botones; cerrar y reabrir; cambiar el tema del sistema | ☐ |
| 6 | Documentos (`architecture.md`, `conventions.md`, `CLAUDE.md`, `estructura.md`), revisión de paquetes y compilación completa | Todos | `dotnet list <proyecto> package --vulnerable --include-transitive`; compilar los dos targets; tests | ☐ |

## Verificaciones manuales

| Fecha | Plataforma | Criterio | Resultado |
|---|---|---|---|
