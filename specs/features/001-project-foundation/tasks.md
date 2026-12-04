# Tareas — 001 Base del proyecto

Se hacen en orden. Cada tarea deja el proyecto compilando y los tests en verde.

| # | Tarea | Criterios | Verificación | Estado |
|---|---|---|---|---|
| 1 | Crear `Vault.Core` y `Vault.Tests` con sus paquetes, `INavigationService` y tests | CA-01, CA-02, CA-03 | `dotnet test Vault.Tests/Vault.Tests.csproj` | ☑ |
| 2 | Navegación Shell, DI, pantalla provisional y retirada de la plantilla | CA-05, CA-06 | Compilar los dos targets; abrir la app | ☑ |
| 3 | `ApplicationId` y manifiesto Android | CA-07 | Inspeccionar el manifiesto de Release | ☑ |
| 4 | Revisar paquetes, compilación completa y documentos de estado | CA-04, CA-05 | `dotnet list <proyecto> package --vulnerable --include-transitive` | ☑ |

## Verificaciones manuales

| Fecha | Plataforma | Criterio | Resultado |
|---|---|---|---|
| 2026-12-03 | Windows | CA-06 | El agente abrió la app: la ventana solo expone el texto «Vault» (título y centro). Pendiente de confirmación del usuario; Android sin probar |
| 2026-12-03 | Android | CA-07 | El agente inspeccionó el APK Release con `aapt2`: `com.vaultapp.hidden`, sin `INTERNET` ni `ACCESS_NETWORK_STATE`, `allowBackup=false`, reglas de extracción incluidas. El único permiso es el interno de AndroidX `DYNAMIC_RECEIVER_NOT_EXPORTED_PERMISSION`. Pendiente de confirmación del usuario |
| 2026-12-03 | Android y Windows | CA-04 | El agente ejecutó la revisión en los tres proyectos: sin paquetes vulnerables ni en desuso; versiones nuevas fijas. Pendiente de confirmación del usuario |
| 2026-12-03 | Android y Windows | CA-05 | El agente compiló la solución completa: 0 errores y 0 advertencias. Pendiente de confirmación del usuario |
| 2026-12-04 | Android y Windows | CA-04, CA-05 | El agente repitió la revisión: sin paquetes vulnerables en los tres proyectos; compilación completa sin incremental con 0 errores y 0 advertencias; 2 tests en verde. Pendiente de confirmación del usuario |
| 2026-12-04 | Windows | CA-06 | El agente abrió la compilación Debug: título «Vault» y los únicos textos de la ventana son «Vault». Pendiente de confirmación del usuario |
| 2026-12-04 | Android | CA-06 | Sin probar: no hay dispositivo conectado y el emulador no arranca (falta el controlador de aceleración por hardware) |
| 2026-12-04 | Android | CA-07 | El agente repitió la inspección sobre un APK Release nuevo con `aapt2`: mismo resultado que el 2026-12-03. Pendiente de confirmación del usuario |
