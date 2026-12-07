# Tareas — 002 Preferencias, idioma y tema

Se hacen en orden. Cada tarea deja el proyecto compilando y los tests en verde.

| # | Tarea | Criterios | Verificación | Estado |
|---|---|---|---|---|
| 1 | Modelos, `IPreferencesStore`, `SettingsService` y su doble, con tests primero | CA-01, CA-02, CA-03, CA-04, CA-05, CA-06, CA-07 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 2 | `.resx` en español e inglés, `NeutralLanguage`, `ResourceKeys` y `Localizer`, con tests primero | CA-08, CA-09 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 3 | Paleta en `Colors.xaml` y su test | CA-10 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 4 | `PlaceholderViewModel` con los comandos provisionales y sus tests | CA-07 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 5 | `MauiPreferencesStore`, `AppearanceService`, estilos dinámicos, DI y pantalla provisional localizada | CA-11, CA-12 | Compilar los dos targets; abrir la app y pulsar los tres botones; cerrar y reabrir; cambiar el tema del sistema | ☑ |
| 6 | Documentos (`architecture.md`, `conventions.md`, `CLAUDE.md`, `estructura.md`), revisión de paquetes y compilación completa | Todos | `dotnet list <proyecto> package --vulnerable --include-transitive`; compilar los dos targets; tests | ☑ |

## Verificaciones manuales

| Fecha | Plataforma | Criterio | Resultado |
|---|---|---|---|
| 2026-12-07 | Windows | CA-11 | El agente abrió la compilación Debug y pulsó los botones con UI Automation. Idioma: los cuatro textos pasan de español a inglés y vuelven. Tema: Sistema → Claro → Oscuro → Sistema; en capturas, Verde claro `#E8F5E9` y oscuro `#10231A`, Predeterminado oscuro `#121212`. Color: 16 cambios seguidos (dos vueltas a la paleta), con el nombre visible actualizado. Al cerrar y reabrir conserva idioma, tema y color. Pendiente de confirmación del usuario |
| 2026-12-07 | Windows | CA-11 | Incidencia: en la primera ejecución la ventana se cerró tras el primer «Cambiar color» (la preferencia sí quedó guardada) y en el siguiente arranque se cerró sola. No dejó excepción en el registro de eventos ni con un registro temporal de excepciones no controladas. No se reprodujo en 5 arranques ni en 26 cambios seguidos. Queda abierta |
| 2026-12-07 | Windows | CA-12 | Sin probar: requiere cambiar el tema de Windows con la app abierta y tema `Sistema` |
| 2026-12-07 | Android | CA-11, CA-12 | Sin probar: no hay dispositivo ni emulador disponible (ver 001) |
