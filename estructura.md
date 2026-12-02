# Estructura de Vault

Mapa del repositorio, de la arquitectura, del harness y de la forma de redactar specs. Refleja el estado al **2026-12-02**.

Este documento resume; no manda. Si contradice a `specs/constitution.md`, `docs/`, `CLAUDE.md` o `.claude/`, valen esos archivos y hay que corregir este.

## 1. Descripción de la app

Vault es una app .NET MAUI para **guardar contenido cifrado en el dispositivo**. No tiene backend ni usa la red.

| Aspecto | Definición |
|---|---|
| Funcionamiento | Todo offline. Sin telemetría, analítica ni anuncios |
| Acceso | Contraseña maestra, sin recuperación. Biometría opcional, nunca la sustituye |
| Contenido | Entradas con título, contenido y fechas, todo dentro del texto cifrado |
| Cifrado | AES-256-GCM, con PBKDF2-HMAC-SHA256 o Argon2id como KDF |
| Almacenamiento | SQLite local |
| Bloqueo | Al pasar a segundo plano y por inactividad |
| Idioma | Textos de usuario en español; código en inglés |
| Fuera del alcance actual | Respaldo, exportación, importación y otros idiomas |

### Estado actual

**Lo descrito arriba es el objetivo; todavía no está implementado.**

| Elemento | Estado |
|---|---|
| App `Vault/` | Plantilla MAUI sin modificar: pantalla "Hello, World!" con un contador |
| `Vault.Core`, `Vault.Tests` | No existen |
| `CommunityToolkit.Mvvm`, `sqlite-net-pcl`, xUnit | No instalados |
| Specs en `specs/features/` | Ninguna |
| ADR-0001 y ADR-0002 | `Propuesta`, sin aceptar |
| Git | Rama principal `main`, remoto `origin` en GitHub |

### Stack

- .NET 10 y MAUI. Targets: `net10.0-android`, `net10.0-windows10.0.19041.0`. La app se enfoca solo en Android y Windows.
- Paquetes referenciados hoy: `Microsoft.Maui.Controls` (`$(MauiVersion)`) y `Microsoft.Extensions.Logging.Debug` 10.0.0.
- Previstos: `CommunityToolkit.Mvvm`, `sqlite-net-pcl`, `System.Security.Cryptography`, xUnit.
- XAML con generación de código (`MauiXamlInflator=SourceGen`), `Nullable` e `ImplicitUsings` activados.

## 2. Estructura del repositorio

### Actual

```
Vault_Maui/
├── CLAUDE.md                    instrucciones del proyecto para el agente
├── estructura.md                este documento
├── Vault.slnx                   solución (incluye también documentos y harness)
├── .gitignore                   .vs/
├── .claude/
│   ├── settings.json            permisos
│   └── commands/                sdd-spec, sdd-plan, sdd-tasks, sdd-implement
├── specs/
│   ├── constitution.md          principios no negociables
│   ├── templates/               spec.md, plan.md, tasks.md
│   └── features/                vacía
├── docs/
│   ├── architecture.md          capas, plataformas, datos
│   ├── conventions.md           código, errores, accesibilidad, localización, tests
│   └── decisions/               0000-template, 0001, 0002
└── Vault/                       app MAUI
    ├── Vault.csproj
    ├── .gitignore               bin/, obj/, .vs/, *.user
    ├── MauiProgram.cs           arranque, fuentes, logging de depuración
    ├── App.xaml(.cs)            recursos globales y ventana principal
    ├── AppShell.xaml(.cs)       navegación Shell, una sola ruta: MainPage
    ├── MainPage.xaml(.cs)       pantalla de la plantilla
    ├── Platforms/               Android, Windows
    ├── Properties/              launchSettings.json
    └── Resources/               AppIcon, Fonts, Images, Raw, Splash, Styles
```

`bin/`, `obj/`, `.vs/` y `*.user` son locales y no forman parte del código.

### Objetivo (ADR-0001)

```
Vault/            app MAUI: Views, Services de plataforma, Platforms, Resources
Vault.Core/       net10.0, sin MAUI: Models, Services, ViewModels, Resources/Strings
Vault.Tests/      net10.0, xUnit
```

## 3. Arquitectura

### Dependencias

```mermaid
graph LR
    App["Vault (app MAUI)"] --> Core["Vault.Core (net10.0)"]
    Tests["Vault.Tests (xUnit)"] --> Core
    Core --> DB[("SQLite local")]
```

`Vault.Core` no referencia MAUI. Por eso se puede probar sin emulador ni workloads de plataforma.

### Capas

| Ubicación | Contiene | No va aquí |
|---|---|---|
| `Vault.Core/Models` | Entradas, cabecera del vault, filas persistidas | Lógica, tipos de MAUI |
| `Vault.Core/Services` | Cifrado, KDF, repositorio, sesión, bloqueo | UI |
| `Vault.Core/ViewModels` | `ObservableObject`, `[ObservableProperty]`, `[RelayCommand]` | `Shell`, `Application`, controles |
| `Vault/Views` | XAML y code-behind mínimo | Reglas, datos, cifrado |
| `Vault/Services` | Navegación, diálogos, rutas | Reglas de negocio |
| `Vault/Platforms` | Código nativo | Reglas de negocio |

Reglas:

- MVVM. Las Views solo enlazan a ViewModels, con bindings compilados (`x:DataType`).
- Las APIs de MAUI (`Shell`, `SecureStorage`, etc.) van detrás de interfaces.
- Todo se registra en `MauiProgram.cs`: servicios con estado de sesión como singleton; páginas y ViewModels como transient.
- Navegación Shell detrás de `INavigationService`; rutas en `AppShell`.
- Sin Clean Architecture, mediadores ni repositorios genéricos.

### Datos y cifrado (ADR-0002, propuesto)

```mermaid
graph TD
    P["Contraseña maestra (NFC, UTF-8)"] -->|"PBKDF2, 600.000 iteraciones, salt 32 B"| KEK["Clave de cifrado de claves"]
    KEK -->|"AES-256-GCM: envuelve"| DK["Clave de datos (32 B aleatorios)"]
    DK -->|"HKDF-SHA256, salt nuevo por cifrado"| RK["Clave de registro"]
    RK -->|"AES-256-GCM, nonce nuevo"| E["JSON: title, content, createdUtc, updatedUtc"]
```

| Tabla | Contenido |
|---|---|
| `VaultHeader` (una fila) | Versión de formato, algoritmo y parámetros del KDF, salt, clave de datos envuelta |
| `VaultEntry` | `Id` (GUID), versión de formato, salt, nonce, ciphertext, tag |

- La base vive en `FileSystem.AppDataDirectory`. Listar y ordenar se hace en memoria tras descifrar.
- Cambiar la contraseña o el KDF solo vuelve a envolver la clave de datos.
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
| 2 | Criptografía | AES-256-GCM, salt y nonce nuevos en cada cifrado, formato versionado, nada propio |
| 3 | Secretos | La contraseña y la clave derivada no se persisten; nada sensible en logs |
| 4 | Exposición en uso | Bloqueo, borrado de buffers, limpieza del portapapeles, protección ante capturas |
| 5 | Integridad | Sin recuperación de contraseña; un error nunca destruye datos |
| 6 | Simplicidad | La solución más pequeña; cada dependencia se justifica y se revisa |

Cambiar un principio exige modificar la constitución, un ADR y la aprobación del usuario.

### Convenciones

- Sufijos `XxxPage`, `XxxViewModel`, `IXxxService` / `XxxService`; métodos `Async` con `CancellationToken` si hacen I/O.
- Un tipo público por archivo y namespaces de archivo. Fechas UTC con `TimeProvider`.
- Errores esperables como resultado; fallos de integridad o almacenamiento como excepciones propias.
- Textos en `Vault.Core/Resources/Strings/AppResources.resx`, sin literales en XAML ni ViewModels.
- Accesibilidad con `SemanticProperties`; colores solo desde `Colors.xaml`.
- Tests `Method_Scenario_Result`, dobles escritos a mano, vectores oficiales y casos negativos en cripto.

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
| Tests (cuando exista el proyecto) | `dotnet test Vault.Tests/Vault.Tests.csproj` |
| Vulnerabilidades | `dotnet list <proyecto> package --vulnerable --include-transitive` |

Según `CLAUDE.md`, los dos comandos de compilación se verificaron el 2026-12-02 con el SDK 11.0.100; los de ejecución no se han probado.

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
| Encabezado | `Estado` (solo `Borrador`, `Aprobada` o `Implementada`) y `Fecha` |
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
7. **Textos literales** de errores y advertencias, porque acaban en `AppResources.resx`.
8. **Estados de pantalla completos**: inicial, cargando, vacío, error y éxito, cuando existan.
9. **Dependencias declaradas**: specs previas y ADR que deben estar aceptados.
10. **Sin preguntas abiertas al aprobar.** Una duda pendiente obliga al agente a detenerse o a suponer.
11. **Features pequeñas.** Si no cabe en 2 páginas, dividirla.
12. **No renumerar** `RN` ni `CA` ya referenciados.

### 5.5 Ejemplo ilustrativo

No es una spec del proyecto y sus valores (longitud mínima, textos) son inventados para mostrar el nivel de detalle.

```markdown
# 001 — Create vault

- **Estado**: Borrador
- **Fecha**: 2026-12-02

## Problema y objetivo

La app no tiene vault. El usuario debe poder crear uno protegido con una contraseña maestra.

## Alcance

**Dentro**
- Pantalla de creación y escritura de la cabecera del vault.

**Fuera de alcance**
- Desbloqueo, entradas, biometría y cambio de contraseña.

## Reglas y validaciones

- **RN-01**: la contraseña tiene 12 caracteres como mínimo.
- **RN-02**: la confirmación coincide exactamente con la contraseña.
- **RN-03**: sin aceptar la advertencia de no recuperación no se puede crear.
- **RN-04**: si ya existe un vault, no se sobrescribe.

## Pantallas

- Crear vault: contraseña, confirmación, casilla de advertencia y botón "Crear".
  Errores en texto: "La contraseña debe tener al menos 12 caracteres.",
  "Las contraseñas no coinciden.", "No se pudo crear el vault."

## Seguridad y datos

Crea `VaultHeader` en formato v1 (ADR-0002, que debe estar aceptado).

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un dispositivo sin vault, cuando se crea con una contraseña
      de 12 caracteres, confirmada y con la advertencia aceptada, entonces existe una
      sola fila `VaultHeader` con versión 1.
- [ ] **CA-02** (test): Dada una contraseña de 11 caracteres, cuando se intenta crear,
      entonces se devuelve el error de longitud y no se escribe nada.
- [ ] **CA-03** (test): Dada una confirmación distinta, cuando se intenta crear,
      entonces se devuelve el error de coincidencia y no se escribe nada.
- [ ] **CA-04** (test): Dada la advertencia sin aceptar, cuando se evalúa el comando
      "Crear", entonces no puede ejecutarse.
- [ ] **CA-05** (test): Dado un vault existente, cuando se intenta crear otro,
      entonces se devuelve error y la cabecera no cambia.
- [ ] **CA-06** (manual, Windows y Android): Dado un lector de pantalla activo, cuando
      aparece un error de validación, entonces se anuncia.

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

### La plantilla no cumple la constitución

| Hallazgo | Archivo | Principio |
|---|---|---|
| Permisos `INTERNET` y `ACCESS_NETWORK_STATE` | `Vault/Platforms/Android/AndroidManifest.xml` | §1 |
| `android:allowBackup="true"` | `Vault/Platforms/Android/AndroidManifest.xml` | §1 |

### Antes de la primera feature

- Aceptar o cambiar ADR-0001 y ADR-0002, incluida la elección entre PBKDF2 y Argon2id.
- Crear `Vault.Core` y `Vault.Tests`. Hasta entonces el paso de tests de `/sdd-implement` no puede ejecutarse, así que deben ser las primeras tareas.
- Sustituir `ApplicationId` (`com.companyname.vault`).

### Para automatizar más (opcional)

| Mejora | Efecto |
|---|---|
| Hook que bloquee cambios de código sin spec `Aprobada` | La regla principal deja de depender solo del agente |
| Integración continua con compilación, tests y revisión de vulnerabilidades | Verificación independiente de la sesión |
| Comando de verificación de una spec | Cruce sistemático de `RN`, `CA`, tests y constitución |
| Campo "Depende de" en la plantilla de spec | Orden explícito entre features |

La aprobación de specs y las comprobaciones manuales siguen siendo del usuario: el flujo no está pensado para ejecutarse sin él.
