# Vault

App .NET MAUI para ocultar fotos, videos y archivos en el dispositivo, organizados en carpetas y protegidos por PIN. **Ocultación, no cifrado** (ADR-0002). Sin backend ni red.

## Stack

- .NET 10, MAUI, `net10.0-android`, `net10.0-windows10.0.19041.0`. Solo Android y Windows.
- MVVM con `CommunityToolkit.Mvvm`, DI en `MauiProgram.cs`, navegación Shell.
- SQLite con `sqlite-net-pcl` (índice en claro), verificador del PIN con `System.Security.Cryptography`, tests con xUnit.
- Textos de usuario en español e inglés.

**Estado actual**: base creada (`Vault`, `Vault.Core`, `Vault.Tests`); la app muestra solo una pantalla provisional, que ya aplica idioma, tema y color guardados. Spec 001 `Aprobada`, con las tareas hechas y verificaciones manuales pendientes; 002 `Aprobada`, con las tareas hechas y verificaciones manuales pendientes; 003–006 `Aprobada`; 007–020 en `Borrador`.

## Estructura

```
Vault.slnx
CLAUDE.md
estructura.md         resumen de app, arquitectura, harness y redacción de specs
.gitignore            raíz: .vs/, bin/, obj/, *.user
.claude/settings.json permisos
.claude/commands/     comandos del flujo SDD
specs/
  constitution.md     principios no negociables
  roadmap.md          orden y dependencias de las features
  templates/          plantillas de spec, plan y tasks
  features/NNN-name/  spec.md, plan.md, tasks.md
docs/
  architecture.md     capas, plataformas, datos
  conventions.md      código, errores, accesibilidad, localización, tests
  decisions/          ADR
Vault/                app MAUI: Views, servicios de plataforma, Platforms/, Resources/
Vault.Core/           net10.0 sin MAUI: Models, Services, ViewModels
Vault.Tests/          xUnit
```

## Comandos

Desde la raíz del repo.

| Acción | Comando |
|---|---|
| Compilar Windows | `dotnet build Vault/Vault.csproj -f net10.0-windows10.0.19041.0` |
| Compilar Android | `dotnet build Vault/Vault.csproj -f net10.0-android` |
| Ejecutar en Windows | `dotnet run --project Vault/Vault.csproj -f net10.0-windows10.0.19041.0` |
| Ejecutar en Android (emulador o dispositivo) | `dotnet build Vault/Vault.csproj -t:Run -f net10.0-android` |
| Tests | `dotnet test Vault.Tests/Vault.Tests.csproj` |

Compilación y tests verificados el 2026-12-03 (SDK 11.0.100). Los comandos de ejecución no se probaron todavía.

## Git

- Repositorio Git con rama principal `main` y remoto `origin` en GitHub.
- Antes de cambiar o borrar archivos, revisa `git status`; después, revisa `git diff` y los archivos sin seguimiento.
- `bin/`, `obj/`, `.vs/` y `*.user` no se versionan.
- Commit o push solo si el usuario lo pide.

## Reglas de arquitectura

- `Vault` depende de `Vault.Core`; `Vault.Core` no referencia MAUI.
- Views sin lógica: enlazan a ViewModels. ViewModels no usan `Shell`, `SecureStorage` ni otras APIs de MAUI: van detrás de interfaces.
- Detalle en `docs/architecture.md` y `docs/conventions.md`.

## Seguridad

Lee `specs/constitution.md` antes de tocar almacenamiento, PIN, bloqueo, logs, textos sobre protección o permisos. Prevalece sobre cualquier spec.

Ningún texto de la app dice «cifrado», «encriptado» ni «seguro» (excepción en constitución §2).

## Flujo SDD

1. `/sdd-spec` escribe `spec.md` en `Borrador`. Solo el usuario la pasa a `Aprobada`.
2. `/sdd-plan` escribe `plan.md`.
3. `/sdd-tasks` escribe `tasks.md`.
4. `/sdd-implement` implementa una tarea cada vez. Con todas hechas y los criterios verificados, la spec pasa a `Implementada`.

- Sin spec `Aprobada` no se escribe código de producción.
- Si el código debe diverger de la spec o del plan, se actualiza primero el documento y se avisa.
- Un arreglo sin cambio de comportamiento no necesita spec: basta un test que lo reproduzca.
- Los archivos nuevos de `specs/` y `docs/` se añaden a `Vault.slnx`.
- Si cambian el stack, la estructura, el harness o el flujo, actualiza `CLAUDE.md` y `estructura.md`.
