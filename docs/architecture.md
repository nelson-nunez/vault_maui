# Arquitectura

Proyectos creados en la spec 001 (ADR-0001); las capas se completan con cada spec.

## Proyectos y capas

| Dónde | Contenido | No va aquí |
|---|---|---|
| `Vault.Core/Models` | Archivos, carpetas, preferencias, filas persistidas | Lógica, tipos de MAUI |
| `Vault.Core/Services` | Interfaces e implementaciones: almacenamiento oculto, índice, PIN, sesión, bloqueo, preferencias | UI |
| `Vault.Core/ViewModels` | `ObservableObject`, `[ObservableProperty]`, `[RelayCommand]` | `Shell`, `Application`, controles |
| `Vault/Views` | Páginas XAML y su code-behind mínimo | Reglas, acceso a datos |
| `Vault/Services` | Implementaciones con APIs de MAUI: navegación, diálogos, rutas, selectores | Reglas de negocio |
| `Vault/Platforms` | Código nativo de cada plataforma | Reglas de negocio |

- Todo se registra en `MauiProgram.cs`. Servicios con estado de sesión: singleton. Páginas y ViewModels: transient.
- Navegación Shell detrás de `INavigationService`; las rutas se registran en `AppShell`.
- Sin capas adicionales (nada de Clean Architecture, mediadores ni repositorios genéricos).
- El motor de almacenamiento accede a disco a través de una abstracción del sistema de archivos, sustituible en tests.

## Plataformas

| Plataforma | Mínimo en `Vault.csproj` | Soporte |
|---|---|---|
| Windows (sin empaquetar) | 10.0.17763 | Soportada |
| Android | API 21 | Soportada |

Código por plataforma, por orden de preferencia:

1. Interfaz en `Vault.Core`, implementación en `Vault/Services` o `Vault/Platforms/<plataforma>`.
2. Clase parcial con la mitad nativa en `Platforms/<plataforma>`.
3. `#if ANDROID` / `WINDOWS` solo en `Vault`, en bloques cortos. Nunca en `Vault.Core`.

## Datos

Modelo de ocultación, sin cifrado (ADR-0002). Todo bajo `FileSystem.AppDataDirectory`.

| Dato | Dónde |
|---|---|
| Archivos importados | `.vault/<GUID de 32 hex>.dat`, copia sin transformar |
| Miniaturas | Dentro de `.vault/`, máximo 256 px por lado |
| `.nomedia` | `.vault/.nomedia`. En Windows, además, atributo oculto |
| Índice | SQLite en claro: `FileId`, nombre original, extensión, MIME, tamaño, fechas, `FolderId`, `DeletedUtc` |
| Carpetas | Solo en el índice; sin subcarpetas ni directorios en disco |
| Verificador del PIN | `SecureStorage` |
| Preferencias de apariencia (idioma, tema, color de fondo) | `Preferences` de MAUI detrás de `IPreferencesStore`; claves `settings.*` |

### Flujos

- **Importar**: copiar a `.vault/` → verificar tamaño → registrar en el índice → borrar el original si corresponde. Si falla un paso, el original queda intacto.
- **Exportar**: copiar desde `.vault/` al destino elegido con el nombre y la extensión originales.
- **Arranque**: borrar copias incompletas (`.tmp`) y temporales. Los `.dat` sin fila en el índice (huérfanos) se conservan. Las reglas exactas las fija cada spec.

## Versionado y migraciones

- Esquema: `PRAGMA user_version`.
- Migraciones secuenciales (N → N+1) en código, cada una en una transacción y con un test que parte de una base de la versión anterior.
- Antes de migrar se copia el archivo de la base; la copia se borra si la migración termina bien.
- Una base con versión mayor que la conocida no se abre ni se modifica.

## Respaldo

La exportación de archivos está dentro del alcance (hoja de ruta). La copia de seguridad del vault completo está fuera y requiere su propia spec.
