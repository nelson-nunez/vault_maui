# Plan — 002 Preferencias, idioma y tema

## Enfoque

`Vault.Core` define las preferencias, su servicio y un `Localizer` que sirve los textos de los `.resx` y avisa cuando cambia el idioma. El servicio guarda en un almacén clave-valor abstracto; en la app, ese almacén es `Preferences` de MAUI. Un servicio de apariencia en `Vault` escucha los cambios de preferencias y del tema del sistema y los aplica sin reiniciar: `UserAppTheme`, un recurso dinámico con el color de fondo de las páginas y la cultura del `Localizer`.

Los colores de la paleta viven en `Colors.xaml` (convenciones: colores solo desde ahí); `Vault.Core` solo conoce sus claves.

## Cambios

| Proyecto / archivo | Cambio |
|---|---|
| `Vault.Core/Models/AppLanguage.cs` | Enum `Spanish`, `English` |
| `Vault.Core/Models/ThemePreference.cs` | Enum `System` (por defecto), `Light`, `Dark` |
| `Vault.Core/Models/BackgroundColorOption.cs` | Enum con las 8 claves de la tabla, en su orden; `Default` primero |
| `Vault.Core/Models/AppSettings.cs` | Record con `ChosenLanguage` (`AppLanguage?`), `EffectiveLanguage`, `Theme` y `BackgroundColor` |
| `Vault.Core/Services/IPreferencesStore.cs` | `string? Get(string key)` y `void Set(string key, string value)` |
| `Vault.Core/Services/ISettingsService.cs`, `SettingsService.cs` | Lee y guarda las tres preferencias, resuelve el idioma (RN-01 a 03) y emite `SettingsChanged` con el `AppSettings` nuevo. Valores guardados: `es`/`en` y el nombre del enum. Un valor desconocido se lee como el valor por defecto (RN-08) |
| `Vault.Core/Services/Localizer.cs` | `ObservableObject` con indexador `this[string key]` sobre `ResourceManager`; `SetLanguage(AppLanguage)` fija `CultureInfo.CurrentUICulture` y `DefaultThreadCurrentUICulture` y avisa con `PropertyChanged` de nombre vacío (refresca todos los enlaces) |
| `Vault.Core/Services/ResourceKeys.cs` | Constantes de las claves usadas desde código, incluida `AboutProtectionNotice`, la exceptuada por RN-11 (su texto llega con la pantalla «Acerca de») |
| `Vault.Core/Resources/Strings/AppResources.resx`, `AppResources.en.resx` | Nombres de los 8 colores y textos de la pantalla provisional |
| `Vault.Core/Vault.Core.csproj` | `NeutralLanguage` = `es`, para que el recurso neutro sea el español |
| `Vault.Core/ViewModels/PlaceholderViewModel.cs` | Muestra el nombre del color vigente y tres comandos provisionales que alternan idioma, tema y color, para verificar CA-11 sin la pantalla de 017 |
| `Vault/Services/MauiPreferencesStore.cs` | `IPreferencesStore` sobre `Preferences.Default` |
| `Vault/Services/AppearanceService.cs` | Aplica preferencias al arrancar y en cada `SettingsChanged`; escucha `Application.RequestedThemeChanged` para la variante del color (RN-06, CA-12). Fija `Resources["PageBackgroundColor"]` con `Background<Clave><Light|Dark>` de `Colors.xaml` |
| `Vault/Resources/Styles/Colors.xaml` | 16 colores `Background<Clave>Light` / `Background<Clave>Dark` con los valores de la tabla |
| `Vault/Resources/Styles/Styles.xaml` | El estilo `Page` y `Shell.BackgroundColor` usan `{DynamicResource PageBackgroundColor}` |
| `Vault/App.xaml.cs` | Añade el `Localizer` a los recursos de la app y arranca `AppearanceService` antes de crear la ventana |
| `Vault/Views/PlaceholderPage.xaml(.cs)` | Textos por `Localizer`, botones provisionales enlazados al ViewModel, recibe el ViewModel por DI |
| `Vault/MauiProgram.cs` | Registra store, servicio de preferencias, `Localizer` y apariencia (singleton); ViewModel (transient). La cultura del sistema se captura al arrancar, antes de aplicar ningún idioma |
| `Vault.Tests/Fakes/InMemoryPreferencesStore.cs` | Doble del almacén |
| `Vault.Tests/Services/SettingsServiceTests.cs` | CA-01 a CA-07 |
| `Vault.Tests/Resources/AppResourcesTests.cs` | CA-08 y CA-09, leyendo los dos conjuntos con `ResourceManager.GetResourceSet` (recurso neutro y satélite `en`, sin padres) |
| `Vault.Tests/Resources/BackgroundPaletteTests.cs` | CA-10: recorre el enum y comprueba en `Colors.xaml` (enlazado al proyecto de tests y copiado a la salida) las dos variantes con los valores de la tabla |
| `Vault.Tests/ViewModels/PlaceholderViewModelTests.cs` | Los comandos provisionales cambian la preferencia correspondiente |
| `docs/architecture.md`, `docs/conventions.md` | Preferencias en la tabla de datos; enlace de textos en XAML con `Localizer` |

Los textos de la pantalla provisional («Pantalla provisional», «Cambiar idioma», «Cambiar tema», «Cambiar color») desaparecen con ella. «Vault» sigue literal: es el nombre del producto.

## Dependencias nuevas

Ninguna. `Preferences`, `UserAppTheme` y `RequestedThemeChanged` vienen con MAUI 10.0.110 (verificado en el paquete restaurado); `ResourceManager` y `CultureInfo`, con .NET.

## Datos y seguridad

- Tres claves en `Preferences`: `settings.language`, `settings.theme`, `settings.background`. Datos no sensibles; ni PIN ni verificador (constitución §3).
- Sin migraciones: ausencia o valor ilegible equivale al valor por defecto, sin borrar ni reescribir el guardado (§5).
- Android: `Preferences` queda en `SharedPreferences`, ya excluido de copias por `allowBackup="false"` y las reglas de extracción (§1).
- RN-11 se comprueba con test sobre los dos `.resx` (§2).

## Plataformas

- Sin código en `Platforms/`. `AppearanceService` usa solo APIs comunes de MAUI.
- Windows sin empaquetar: `Preferences` guarda en un archivo de la carpeta local de la app; se comprueba con CA-11 cerrando y reabriendo.
- A mano en Android y Windows: CA-11 (los tres botones provisionales) y CA-12 (cambiar el tema del sistema con la app abierta y tema `Sistema`).

## Riesgos

- Refresco de enlaces compilados con indexador al cambiar el idioma: se avisa con nombre de propiedad vacío; se comprueba en CA-11. Si no refresca, se avisa con `Item[]`.
- Cultura del sistema: tras fijar `CurrentUICulture` ya no refleja el sistema; por eso se captura una vez al arrancar. Un cambio de idioma del sistema con la app abierta se aplica al reiniciar (no lo pide la spec).
- `DynamicResource` en setters de estilo: si una plataforma no lo refresca, se fija `BackgroundColor` en la página al aplicar. Se comprueba en CA-11.
- Satélite `en` de `Vault.Core` en el APK y en la salida de Windows: se comprueba en CA-11 (los textos cambian a inglés).
