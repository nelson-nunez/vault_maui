# Estructura de Vault

Mapa del repositorio, de la arquitectura, del harness y de la forma de redactar specs. Refleja el estado al **2026-12-03**.

Este documento resume; no manda. Si contradice a `specs/constitution.md`, `docs/`, `CLAUDE.md` o `.claude/`, valen esos archivos y hay que corregir este.

## 1. Descripción de la app

Vault es una app .NET MAUI para **ocultar fotos, videos y archivos en el dispositivo**. No tiene backend ni usa la red.

| Aspecto | Definición |
|---|---|
| Funcionamiento | Todo offline. Sin telemetría, analítica ni anuncios |
| Acceso | PIN numérico, sin recuperación. Biometría opcional, nunca lo sustituye |
| Contenido | Fotos, videos y archivos en carpetas lógicas, sin subcarpetas |
| Protección | Ocultación, **sin cifrado** (ADR-0002) |
| Almacenamiento | Carpeta oculta de la app e índice SQLite en claro |
| Bloqueo | Segundo plano, pantalla apagada o sesión bloqueada, e inactividad |
| Idioma | Textos de usuario en español e inglés; código en inglés |
| Exportación | Dentro del alcance; restaura nombre y extensión |
| Fuera del alcance actual | iOS, cifrado real, copia de seguridad, subcarpetas, notas de texto |

### Estado actual

**Lo descrito arriba es el objetivo; todavía no está implementado.**

| Elemento | Estado |
|---|---|
| App `Vault/` | Pantalla provisional localizada con botones para alternar idioma, tema y color; navegación Shell, DI y apariencia aplicada sin reiniciar |
| `Vault.Core`, `Vault.Tests` | `INavigationService`, rutas, preferencias, `Localizer`, `.resx` es/en y `PlaceholderViewModel`; 42 tests |
| `CommunityToolkit.Mvvm`, `sqlite-net-pcl`, xUnit | Instalados |
| Specs en `specs/features/` | 001 `Aprobada`, verificaciones manuales pendientes; 002 `Aprobada`, con las tareas hechas y verificaciones manuales pendientes; 003–006 `Aprobada`; 007–020 en `Borrador`; orden en `specs/roadmap.md` |
| ADR | 0001 y 0002 `Aceptada` |
| Git | Rama principal `main`, remoto `origin` en GitHub |

### Stack

- .NET 10 y MAUI. Targets: `net10.0-android`, `net10.0-windows10.0.19041.0`. La app se enfoca solo en Android y Windows.
- App: `Microsoft.Maui.Controls` (`$(MauiVersion)`) y `Microsoft.Extensions.Logging.Debug` 10.0.0.
- Core: `CommunityToolkit.Mvvm` 8.4.2 y `sqlite-net-pcl` 1.11.285. `System.Security.Cryptography` solo para el verificador del PIN.
- Tests: `xunit.v3` 3.2.2, `xunit.runner.visualstudio` 3.1.5 y `Microsoft.NET.Test.Sdk` 18.12.0.
- XAML con generación de código (`MauiXamlInflator=SourceGen`), `Nullable` e `ImplicitUsings` activados.

## 2. Estructura del repositorio

### Actual

```
Vault_Maui/
├── CLAUDE.md                    instrucciones del proyecto para el agente
├── estructura.md                este documento
├── Vault.slnx                   solución (incluye también documentos y harness)
├── .gitignore                   .vs/, bin/, obj/, *.user
├── .claude/
│   ├── settings.json            permisos
│   └── commands/                sdd-spec, sdd-plan, sdd-tasks, sdd-implement
├── specs/
│   ├── constitution.md          principios no negociables
│   ├── roadmap.md               orden, dependencias y backlog
│   ├── templates/               spec.md, plan.md, tasks.md
│   └── features/                001 a 020
├── docs/
│   ├── architecture.md          capas, plataformas, datos
│   ├── conventions.md           código, errores, accesibilidad, localización, tests
│   └── decisions/               0000-template, 0001, 0002
├── Vault/                       app MAUI
│   ├── Vault.csproj
│   ├── .gitignore               bin/, obj/, .vs/, *.user
│   ├── MauiProgram.cs           arranque, fuentes, DI, logging de depuración
│   ├── App.xaml(.cs)            recursos globales y ventana principal
│   ├── AppShell.xaml(.cs)       navegación Shell, ruta provisional
│   ├── Views/                   PlaceholderPage (localizada, controles provisionales)
│   ├── Services/                ShellNavigationService, MauiPreferencesStore, AppearanceService
│   ├── Platforms/               Android, Windows
│   ├── Properties/              launchSettings.json
│   └── Resources/               AppIcon, Fonts, Splash, Styles
├── Vault.Core/                  net10.0, sin MAUI: Models (preferencias), Services (navegación, preferencias, Localizer),
│                                ViewModels (PlaceholderViewModel), Resources/Strings (AppResources es/en)
└── Vault.Tests/                 net10.0, xUnit
```

`bin/`, `obj/`, `.vs/` y `*.user` son locales y no forman parte del código.

### Objetivo (ADR-0001)

`Vault.Core` completa sus Models, Services y ViewModels a medida que avancen las specs.

## 3. Arquitectura

### Dependencias

```mermaid
graph LR
    App["Vault (app MAUI)"] --> Core["Vault.Core (net10.0)"]
    Tests["Vault.Tests (xUnit)"] --> Core
    Core --> DB[("Índice SQLite")]
    Core --> FS[("Carpeta oculta .vault")]
```

`Vault.Core` no referencia MAUI. Por eso se puede probar sin emulador ni workloads de plataforma.

### Capas

| Ubicación | Contiene | No va aquí |
|---|---|---|
| `Vault.Core/Models` | Archivos, carpetas, preferencias, filas persistidas | Lógica, tipos de MAUI |
| `Vault.Core/Services` | Almacenamiento oculto, índice, PIN, sesión, bloqueo, preferencias | UI |
| `Vault.Core/ViewModels` | `ObservableObject`, `[ObservableProperty]`, `[RelayCommand]` | `Shell`, `Application`, controles |
| `Vault/Views` | XAML y code-behind mínimo | Reglas, datos |
| `Vault/Services` | Navegación, diálogos, rutas, selectores | Reglas de negocio |
| `Vault/Platforms` | Código nativo | Reglas de negocio |

Reglas:

- MVVM. Las Views solo enlazan a ViewModels, con bindings compilados (`x:DataType`).
- Las APIs de MAUI (`Shell`, `SecureStorage`, etc.) van detrás de interfaces.
- Todo se registra en `MauiProgram.cs`: servicios con estado de sesión como singleton; páginas y ViewModels como transient.
- Navegación Shell detrás de `INavigationService`; rutas en `AppShell`.
- Sin Clean Architecture, mediadores ni repositorios genéricos.

### Datos y ocultación (ADR-0002)

```mermaid
graph LR
    O["Original"] -->|"1. copiar"| H[".vault/GUID.dat"]
    H -->|"2. verificar tamaño"| I[("3. registrar en índice")]
    I -->|"4. solo entonces"| D["borrar original"]
    H -->|"exportar"| X["nombre y extensión originales"]
```

- Todo vive en `FileSystem.AppDataDirectory`. El PIN solo deja un verificador con salt en `SecureStorage`.
- Migraciones secuenciales con `PRAGMA user_version`, en transacción, con copia previa del archivo y un test por versión. Una base de versión mayor que la conocida no se abre.

### Plataformas

| Plataforma | Mínimo | Soporte |
|---|---|---|
| Windows (sin empaquetar) | 10.0.17763 | Soportada |
| Android | API 21 | Soportada |

Código por plataforma, por preferencia: interfaz en `Vault.Core` con implementación en la app; clase parcial; `#if` cortos solo en `Vault`.

### Principios de la constitución

| § | Principio | En breve |
|---|---|---|
| 1 | Privacidad y offline-first | Sin envío de datos ni permisos de red; el vault no entra en backups del sistema |
| 2 | Ocultación y honestidad | Se oculta, no se cifra; los textos no prometen cifrado ni seguridad |
| 3 | PIN y datos sensibles | Solo un verificador con salt en `SecureStorage`; nada sensible en logs |
| 4 | Exposición en uso | Sesión obligatoria, bloqueo, límite de intentos, temporales borrados, protección ante capturas |
| 5 | Integridad | Sin recuperación de PIN; un error nunca destruye datos |
| 6 | Simplicidad | La solución más pequeña; cada dependencia se justifica y se revisa |

Cambiar un principio exige modificar la constitución, un ADR y la aprobación del usuario.

### Convenciones

- Sufijos `XxxPage`, `XxxViewModel`, `IXxxService` / `XxxService`; métodos `Async` con `CancellationToken` si hacen I/O.
- Un tipo público por archivo y namespaces de archivo. Fechas UTC con `TimeProvider`.
- Errores esperables como resultado; fallos de integridad o almacenamiento como excepciones propias.
- Textos en `Vault.Core/Resources/Strings/`: `AppResources.resx` (es) y `AppResources.en.resx`, sin literales en XAML ni ViewModels.
- Accesibilidad con `SemanticProperties`; colores solo desde `Colors.xaml`.
- Tests `Method_Scenario_Result`, dobles escritos a mano y tests de integridad (fallos, cancelación, huérfanos).

El detalle está en `docs/conventions.md`.

## 4. Estructura del harness

El harness es el conjunto de archivos que guía y limita al agente que desarrolla.

### Componentes

| Componente | Archivo | Función | Cuándo se lee |
|---|---|---|---|
| Instrucciones | `CLAUDE.md` | Stack, estructura, comandos, reglas, flujo | En cada sesión, automáticamente |
| Constitución | `specs/constitution.md` | Límites no negociables; prevalece sobre cualquier spec | Antes de especificar, planificar o implementar |
| Arquitectura | `docs/architecture.md` | Capas, plataformas, datos | Al planificar e implementar |
| Convenciones | `docs/conventions.md` | Cómo escribir código y tests | Al planificar e implementar |
| Decisiones | `docs/decisions/` | ADR para decisiones difíciles de revertir | Al planificar |
| Plantillas | `specs/templates/` | Forma de spec, plan y tareas | Al crear cada documento |
| Comandos | `.claude/commands/` | Pasos de cada fase | Cuando se invocan |
| Permisos | `.claude/settings.json` | Permite `dotnet build` y `dotnet test` sin preguntar | Siempre |

Precedencia dentro de los documentos del proyecto: la constitución está por encima de cualquier spec. El plan y las tareas derivan de la spec.

### Flujo SDD

```mermaid
graph LR
    I["Idea"] -->|"/sdd-spec"| B["spec.md Borrador"]
    B -->|"aprueba el usuario"| A["spec.md Aprobada"]
    A -->|"/sdd-plan NNN"| P["plan.md"]
    P -->|"/sdd-tasks NNN"| T["tasks.md"]
    T -->|"/sdd-implement NNN (una tarea por vez)"| C["Código y tests"]
    C -->|"quedan tareas"| T
    C -->|"todas hechas y CA verificados"| F["spec.md Implementada"]
```

| Comando | Requiere | Produce | Se detiene |
|---|---|---|---|
| `/sdd-spec <idea o número>` | Constitución y specs relacionadas | `spec.md` en `Borrador` | Pide aprobación; no escribe plan ni código |
| `/sdd-plan <número>` | Spec `Aprobada` | `plan.md` y, si hace falta, un ADR propuesto | Pide confirmación |
| `/sdd-tasks <número>` | Spec `Aprobada` y `plan.md` | `tasks.md` | Muestra la lista |
| `/sdd-implement <número>` | Spec `Aprobada`, plan y tareas | Una tarea implementada y verificada | Informa y señala la siguiente |

Reglas transversales:

- Sin spec `Aprobada` no se escribe código de producción. Solo el usuario la aprueba.
- Si el código debe diverger de la spec o del plan, primero se actualiza el documento y se avisa.
- Un arreglo sin cambio de comportamiento no necesita spec: basta un test que lo reproduzca.
- Los archivos nuevos de `specs/` y `docs/` se añaden a `Vault.slnx`.
- Commit o push solo si el usuario lo pide.
- Si cambian el stack, la estructura, el harness o el flujo, se actualizan `CLAUDE.md` y este documento.

### Git

- Repositorio Git con rama principal `main` y remoto `origin` en GitHub.
- Antes de cambiar o borrar archivos se revisa `git status`; después, `git diff` y los archivos sin seguimiento.
- `bin/`, `obj/`, `.vs/` y `*.user` no se versionan.

### Comandos de verificación

Desde la raíz del repo.

| Acción | Comando |
|---|---|
| Compilar Windows | `dotnet build Vault/Vault.csproj -f net10.0-windows10.0.19041.0` |
| Compilar Android | `dotnet build Vault/Vault.csproj -f net10.0-android` |
| Ejecutar en Windows | `dotnet run --project Vault/Vault.csproj -f net10.0-windows10.0.19041.0` |
| Ejecutar en Android | `dotnet build Vault/Vault.csproj -t:Run -f net10.0-android` |
| Tests | `dotnet test Vault.Tests/Vault.Tests.csproj` |
| Vulnerabilidades | `dotnet list <proyecto> package --vulnerable --include-transitive` |

Según `CLAUDE.md`, compilación y tests se verificaron el 2026-12-03 con el SDK 11.0.100; los comandos de ejecución no se han probado.

### Controles: qué es automático y qué no

| Control | Cómo se aplica hoy |
|---|---|
| Spec aprobada antes de programar | Instrucción escrita; ningún hook lo impide |
| Cumplimiento de la constitución | El agente revisa `git status`, `git diff` y los archivos sin seguimiento |
| Compilación y tests | El agente los ejecuta en `/sdd-implement` |
| Comprobaciones manuales | Las confirma el usuario |
| Integración continua | No existe |

## 5. Cómo redactar specs para desarrollo automatizado

Las secciones 5.1 a 5.3 recogen las reglas vigentes (plantillas y comandos). Las secciones 5.4 a 5.6 son **recomendaciones**: no son obligatorias mientras no se incorporen a las plantillas.

### 5.1 Los tres documentos

Cada feature vive en `specs/features/NNN-name/` (número correlativo, nombre en inglés).

| Documento | Responde | No contiene |
|---|---|---|
| `spec.md` | Qué y por qué | Clases, paquetes ni código |
| `plan.md` | Cómo | Comportamiento nuevo que no esté en la spec |
| `tasks.md` | En qué orden y cómo se verifica | Trabajo fuera del plan |

### 5.2 `spec.md`

Máximo unas 2 páginas, en español.

| Sección | Qué escribir |
|---|---|
| Encabezado | `Estado` (solo `Borrador`, `Aprobada` o `Implementada`), `Fecha` y `Depende de` |
| Problema y objetivo | Máximo 5 líneas |
| Alcance | "Dentro" y "Fuera de alcance". El segundo es obligatorio |
| Reglas y validaciones | `RN-01`, `RN-02`… una regla por ítem |
| Pantallas | Qué muestra, acciones, estados vacío y error |
| Seguridad y datos | Datos sensibles y cambios de formato o esquema, o "No aplica" |
| Criterios de aceptación | `CA-01`… en formato Dado / cuando / entonces, marcados `test` o `manual` (con plataformas) |
| Preguntas abiertas | "Ninguna" cuando estén resueltas |

### 5.3 `plan.md` y `tasks.md`

- **Plan**: enfoque, cambios por proyecto y archivo, dependencias nuevas con versión verificada, datos y seguridad, plataformas, riesgos con su comprobación.
- **Tareas**: tabla `# | Tarea | Criterios | Verificación | Estado`. Pequeñas, en orden, cada una deja el proyecto compilando y los tests en verde. Todos los `CA-xx` quedan cubiertos. `☐` pasa a `☑` solo si la verificación pasó.
- Las verificaciones manuales se anotan con fecha, plataforma, criterio y resultado.

### 5.4 Recomendaciones para que un agente no tenga que adivinar

1. **Valores exactos.** "Se bloquea tras 5 minutos sin interacción", no "se bloquea pronto".
2. **Una regla, un comportamiento.** Si lleva "y además", son dos reglas.
3. **Cada `RN` tiene al menos un `CA`** que la compruebe.
4. **Cubrir los fallos.** Entrada vacía, inválida, límite exacto, datos alterados, operación cancelada.
5. **Resultado observable.** El "entonces" describe un estado, un valor devuelto, un texto o una navegación que se pueda comprobar.
6. **Preferir `test`.** Reservar `manual` para XAML, renderizado y código de plataforma. Escribir los criterios contra `Vault.Core`.
7. **Textos literales** de errores y advertencias en español e inglés, porque acaban en los `.resx`.
8. **Estados de pantalla completos**: inicial, cargando, vacío, error y éxito, cuando existan.
9. **Dependencias declaradas** en `Depende de`: specs previas y ADR que deben estar aceptados.
10. **Sin preguntas abiertas al aprobar.** Una duda pendiente obliga al agente a detenerse o a suponer.
11. **Features pequeñas.** Si no cabe en 2 páginas, dividirla.
12. **No renumerar** `RN` ni `CA` ya referenciados.

### 5.5 Ejemplo ilustrativo

No es una spec del proyecto y sus textos son inventados para mostrar el nivel de detalle.

```markdown
# 099 — Rename folder

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 009

## Problema y objetivo

El usuario no puede corregir el nombre de una carpeta.

## Alcance

**Dentro**
- Renombrar una carpeta existente.

**Fuera de alcance**
- Crear, eliminar y mover carpetas.

## Reglas y validaciones

- **RN-01**: el nombre tiene de 1 a 50 caracteres.
- **RN-02**: el nombre es único sin distinguir mayúsculas.

## Pantallas

- Diálogo «Renombrar»: campo con el nombre actual y botones «Guardar» y «Cancelar».
  Errores: "Escribe un nombre de 1 a 50 caracteres." / "Enter a name of 1 to 50 characters.",
  "Ya existe una carpeta con ese nombre." / "A folder with that name already exists."

## Seguridad y datos

Cambia el nombre en el índice. Sin cambios en disco. El nombre no se registra en logs.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un nombre de 50 caracteres, cuando se guarda, entonces
      el índice contiene el nombre nuevo.
- [ ] **CA-02** (test): Dado un nombre de 0 o 51 caracteres, cuando se guarda, entonces
      se devuelve el error de longitud y el nombre no cambia.
- [ ] **CA-03** (test): Dada una carpeta «Viajes», cuando se renombra otra a «viajes»,
      entonces se devuelve el error de duplicado y el nombre no cambia.

## Preguntas abiertas

- Ninguna.
```

### 5.6 Lista de control antes de aprobar

- [ ] El objetivo cabe en 5 líneas y "Fuera de alcance" está relleno.
- [ ] Cada `RN` tiene un `CA`; cada `CA` está marcado `test` o `manual`.
- [ ] Hay criterios para los casos de error.
- [ ] No quedan términos vagos ("rápido", "seguro", "adecuado") sin un valor.
- [ ] Nada contradice la constitución.
- [ ] Los ADR necesarios están aceptados.
- [ ] "Preguntas abiertas" dice "Ninguna".

## 6. Pendientes detectados

### Antes de seguir

- Confirmar las verificaciones manuales de la spec 001 (`tasks.md`) y pasarla a `Implementada`.
- Revisar y aprobar la spec 002.

### Para automatizar más (opcional)

| Mejora | Efecto |
|---|---|
| Hook que bloquee cambios de código sin spec `Aprobada` | La regla principal deja de depender solo del agente |
| Integración continua con compilación, tests y revisión de vulnerabilidades | Verificación independiente de la sesión |
| Comando de verificación de una spec | Cruce sistemático de `RN`, `CA`, tests y constitución |

La aprobación de specs y las comprobaciones manuales siguen siendo del usuario: el flujo no está pensado para ejecutarse sin él.
