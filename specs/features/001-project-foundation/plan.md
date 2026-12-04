# Plan — 001 Base del proyecto

## Enfoque

Crear `Vault.Core` (con `INavigationService`) y `Vault.Tests`, conectar la app por inyección de dependencias, sustituir la pantalla de plantilla por una provisional y corregir identificador y manifiesto Android (ADR-0001).

## Cambios

| Proyecto / archivo | Cambio |
|---|---|
| `Vault.Core/Vault.Core.csproj` | Nuevo, `net10.0`, con los dos paquetes |
| `Vault.Core/Services/INavigationService.cs` | `GoToAsync(route)` y `GoBackAsync()` |
| `Vault.Core/Services/AppRoutes.cs` | Constantes de rutas |
| `Vault.Tests/` | Nuevo proyecto xUnit; tests de CA-01 y CA-03 con navegación falsa y ViewModel de prueba |
| `Vault/Vault.csproj` | Referencia a `Vault.Core`, `ApplicationId`, sin `dotnet_bot.png` |
| `Vault/Services/ShellNavigationService.cs` | Implementación sobre `Shell` |
| `Vault/Views/PlaceholderPage.xaml(.cs)` | Pantalla provisional con título «Vault» |
| `Vault/MauiProgram.cs`, `App.xaml.cs`, `AppShell.xaml` | Registro en DI y ruta provisional |
| `Vault/MainPage.xaml(.cs)`, `Resources/Images/dotnet_bot.png`, `Resources/Raw/AboutAssets.txt` | Se eliminan |
| `Vault/Platforms/Android/AndroidManifest.xml` | Sin permisos de red; `allowBackup="false"`; reglas de extracción |
| `Vault/Platforms/Android/Resources/xml/data_extraction_rules.xml` | Excluye copia en la nube y transferencia entre dispositivos (Android 12+) |
| `.gitignore`, `Vault.slnx` | `bin/` y `obj/` de los proyectos nuevos; proyectos y documentos |

El texto «Vault» va literal en el XAML: es el nombre del producto. Los `.resx` llegan en 002.

## Dependencias nuevas

Versiones verificadas en nuget.org el 2026-12-03, sin vulnerabilidades ni paquetes en desuso en una prueba aislada.

| Paquete | Versión | Proyecto | Motivo |
|---|---|---|---|
| `CommunityToolkit.Mvvm` | 8.4.2 | Core | MVVM |
| `sqlite-net-pcl` | 1.11.285 | Core | Índice (se usa desde 003) |
| `xunit.v3` | 3.2.2 | Tests | `xunit` 2.x figura como heredado. La 4.x exige otro modo de `dotnet test`, incompatible con el comando de CA-02 |
| `xunit.runner.visualstudio` | 3.1.5 | Tests | Ejecución con `dotnet test` |
| `Microsoft.NET.Test.Sdk` | 18.12.0 | Tests | Ejecución con `dotnet test` |

## Datos y seguridad

Sin datos ni migraciones. Cumple la constitución §1 (sin red, sin copias automáticas) y §6.

## Plataformas

Solo cambia el manifiesto Android. A mano: CA-06 en Android y Windows, CA-07 sobre el manifiesto final de Release.

## Riesgos

- Debug añade `INTERNET`: se comprueba el manifiesto de Release.
- La transferencia entre dispositivos puede depender del fabricante: las reglas son la vía documentada, no una garantía.
- Las bibliotecas nativas de SQLite en Android solo se comprueban al compilar; su uso real se prueba en 003.
