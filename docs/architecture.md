# Arquitectura

Estructura objetivo, todavía no creada (ADR-0001).

## Proyectos y capas

| Dónde | Contenido | No va aquí |
|---|---|---|
| `Vault.Core/Models` | Entradas, cabecera del vault, filas persistidas | Lógica, tipos de MAUI |
| `Vault.Core/Services` | Interfaces e implementaciones: cifrado, KDF, repositorio, sesión, bloqueo | UI |
| `Vault.Core/ViewModels` | `ObservableObject`, `[ObservableProperty]`, `[RelayCommand]` | `Shell`, `Application`, controles |
| `Vault/Views` | Páginas XAML y su code-behind mínimo | Reglas, acceso a datos, cifrado |
| `Vault/Services` | Implementaciones con APIs de MAUI: navegación, diálogos, rutas | Reglas de negocio |
| `Vault/Platforms` | Código nativo de cada plataforma | Reglas de negocio |

- Todo se registra en `MauiProgram.cs`. Servicios con estado de sesión: singleton. Páginas y ViewModels: transient.
- Navegación Shell detrás de `INavigationService`; las rutas se registran en `AppShell`.
- Sin capas adicionales (nada de Clean Architecture, mediadores ni repositorios genéricos).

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

Una base SQLite en `FileSystem.AppDataDirectory`. Esquema y formato criptográfico: ADR-0002.

- `VaultHeader` (una fila): versión de formato, algoritmo y parámetros del KDF, salt, clave de datos envuelta (nonce, ciphertext, tag).
- `VaultEntry`: `Id` (GUID), versión de formato, salt, nonce, ciphertext, tag. Título, contenido y fechas van **dentro** del ciphertext.
- Listar y ordenar se hace en memoria tras descifrar.

## Versionado y migraciones

- Esquema: `PRAGMA user_version`. Formato criptográfico: columna de versión en cada fila.
- Migraciones secuenciales (N → N+1) en código, cada una en una transacción y con un test que parte de una base de la versión anterior.
- Antes de migrar se copia el archivo; la copia (que sigue cifrada) se borra si la migración termina bien.
- Una base con versión mayor que la conocida no se abre ni se modifica.
- Una migración que exija volver a cifrar se ejecuta después de desbloquear.

## Respaldo, exportación e importación

Fuera del alcance actual. Requiere su propia spec.
