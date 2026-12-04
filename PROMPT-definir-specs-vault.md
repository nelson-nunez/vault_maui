# Tarea: redefinir los requisitos de Vault como specs ordenadas (ocultación, sin cifrado)

Lee antes, en este orden: `CLAUDE.md`, `estructura.md`, `specs/constitution.md`, `specs/templates/*`, `docs/architecture.md`, `docs/conventions.md`, `docs/decisions/*` y `.claude/commands/*`.

## 0. Objetivo y alcance de esta tarea

El producto cambió de dirección. Hay que **producir, sin escribir código**:

1. Los ajustes necesarios del harness (constitución, ADR, arquitectura, convenciones, plantillas, `CLAUDE.md`, `estructura.md`).
2. Una hoja de ruta ordenada: `specs/roadmap.md`.
3. Una `spec.md` en estado `Borrador` por cada feature de la sección 3, en ese orden, para desarrollarlas una a una con `/sdd-plan`, `/sdd-tasks` y `/sdd-implement`.

No escribas `plan.md`, `tasks.md` ni código de producción. No cambies ninguna spec a `Aprobada`: eso lo hace solo el usuario. No hagas commit ni push.

## 1. Qué cambia respecto al harness actual

| Tema | Hoy (harness) | Nuevo |
|---|---|---|
| Contenido | Entradas de texto (título y contenido) | Fotos, videos y archivos organizados en carpetas |
| Acceso | Contraseña maestra sin recuperación | PIN numérico, biometría opcional |
| Base SQLite | Entradas cifradas | Índice de metadatos **en claro** |
| Idioma | Solo español | Español e inglés |
| Plataformas | Android y Windows | Sin cambio (iOS queda fuera) |
| Fuera de alcance hoy | Exportación e importación | Ahora **dentro** del alcance |

Efectos que debes revisar y proponer por escrito:

- `specs/constitution.md`: reescribir §2 (Criptografía → Ocultación y honestidad sobre sus límites), §3 (no se persiste el PIN, solo un verificador con sal), §4 (bloqueo, capturas, temporales) y §5 (sin recuperación de PIN, pero un error nunca destruye datos). §1 y §6 se mantienen.
- `docs/architecture.md`: sustituir el flujo de cifrado por el modelo de la sección 2.
- `docs/conventions.md`: localización en `AppResources.resx` (es) y `AppResources.en.resx`; tests de integridad en lugar de vectores criptográficos.
- `specs/templates/spec.md`: añadir el campo **«Depende de»**.
- `CLAUDE.md` y `estructura.md`: reflejar todo lo anterior.
- Archivos pendientes ya detectados: permisos `INTERNET` y `ACCESS_NETWORK_STATE` y `allowBackup="true"` en el manifiesto Android.

**Para y espera mi aprobación del diff del harness antes de crear las specs** (el harness exige constitución + ADR + aprobación del usuario para cambiar un principio).

## 2. Modelo de ocultación (decisión de producto)

- **Qué es.** Ocultación, no cifrado. Protege frente al acceso casual (galería, explorador de archivos, otras apps). **No** protege frente a root, acceso físico con herramientas ni análisis forense.
- **Honestidad.** Ningún texto de la app, ni su descripción, puede decir «cifrado», «encriptado» o «seguro». Usar «oculto» y «privado». Incluir un aviso claro en Opciones («Acerca de»).
- **Mecanismo.** Al importar, el archivo se copia a una carpeta oculta y privada de la app (`FileSystem.AppDataDirectory/.vault/`, nombre con punto, con un archivo `.nomedia`; atributo oculto en Windows). El archivo toma como nombre un GUID de 32 caracteres hexadecimales y la extensión `.dat`.
- **Índice.** El nombre original, extensión, MIME, tamaño, fechas, carpeta lógica y estado de papelera viven en SQLite, en claro. El esquema incluye versión de formato (migraciones con `PRAGMA user_version`), de modo que un cifrado real pueda añadirse en el futuro.
- **Carpetas.** Son lógicas (solo en el índice); no existen en disco. No hay subcarpetas.
- **Exportar.** Restaura el nombre y la extensión originales.
- **PIN.** Se guarda solo un verificador con sal (hash lento) en `SecureStorage`; nunca el PIN. Es un control de acceso a la interfaz, no una clave de nada.
- **Integridad.** Copiar → verificar tamaño → registrar en el índice → solo entonces borrar el original. Si algo falla, el original queda intacto.
- **Desinstalar la app borra todo** (almacenamiento privado). Hay que avisarlo en la interfaz.

### Valores por defecto (úsalos salvo que yo diga otra cosa)

| Tema | Valor |
|---|---|
| PIN | 4 a 8 dígitos numéricos |
| Bloqueo por intentos | 5 fallos seguidos → espera 30 s; escala 1 min, 5 min, 15 min; se reinicia al acertar; persiste al cerrar la app |
| Bloqueo en segundo plano | Inmediato (opciones: inmediato, 30 s, 1 min, 5 min) |
| Bloqueo por inactividad | 5 min |
| Pantalla apagada o sesión de Windows bloqueada | Bloqueo inmediato, no configurable |
| Registro de intrusiones | Máximo 200 registros, el más antiguo se descarta primero |
| Papelera | Retención 30 días (opciones: 7, 30, 90, nunca) |
| Nombre de carpeta | 1 a 50 caracteres, único sin distinguir mayúsculas |
| Nombre de archivo visible | 1 a 100 caracteres, sin `\ / : * ? " < > \|` ni editar la extensión |
| Miniaturas | Máximo 256 px por lado, guardadas en la carpeta oculta |
| Orden de archivos | Por defecto, fecha de importación descendente |
| Paleta de color de fondo | 8 colores fijos |
| Idioma por defecto | El del sistema si es español o inglés; si no, inglés |
| Capturas de pantalla | Bloqueadas (configurable) |
| Borrar originales al importar | Activado (configurable) |

## 3. Hoja de ruta: specs en orden

Cada spec debe caber en unas 2 páginas. Si no cabe, divídela y avísame. Los números son correlativos y no se renumeran. Nombres de carpeta en inglés (`specs/features/NNN-nombre/`).

| # | Nombre | Depende de | Plataformas |
|---|---|---|---|
| 001 | project-foundation | — | Android, Windows |
| 002 | settings-localization-theme | 001 | Android, Windows |
| 003 | hidden-storage-engine | 001 | Android, Windows |
| 004 | pin-setup-unlock | 002, 003 | Android, Windows |
| 005 | auto-lock | 004 | Android, Windows |
| 006 | screen-privacy | 004 | Android, Windows |
| 007 | intrusion-log | 004 | Android, Windows |
| 008 | biometric-unlock | 004, 007 | Android, Windows |
| 009 | home-and-folders | 004, 003 | Android, Windows |
| 010 | import-files | 009 | Android, Windows |
| 011 | remove-originals-after-import | 010 | Android, Windows |
| 012 | folder-view-sort-rename | 010 | Android, Windows |
| 013 | media-viewer | 012 | Android, Windows |
| 014 | trash | 012 | Android, Windows |
| 015 | move-copy-files | 012 | Android, Windows |
| 016 | export | 012 | Android, Windows |
| 017 | user-screen | 002, 009 | Android, Windows |
| 018 | app-icon-switch | 017 | Solo Android |
| 019 | options-screen | 005–008, 011, 014 | Android, Windows |
| 020 | forgot-pin-reset | 004, 019 | Android, Windows |

## 4. Contenido que debe llevar cada spec

Dentro de la spec va el **qué** y los valores exactos; el **cómo** queda para el plan. Los riesgos técnicos que anoto aquí son para que el plan los resuelva, no para la spec.

**001 project-foundation.** Crear `Vault.Core` (net10.0, sin MAUI) y `Vault.Tests` (xUnit); añadir `CommunityToolkit.Mvvm` y `sqlite-net-pcl` (versiones verificadas); DI en `MauiProgram`; `INavigationService` y rutas Shell; retirar la pantalla de plantilla; fijar `ApplicationId`; manifiesto Android sin permisos de red y con `allowBackup=false` (los builds Debug pueden añadir `INTERNET` automáticamente: verificar en Release). Fuera de alcance: pantallas funcionales.

**002 settings-localization-theme.** Servicio de preferencias (idioma, tema, color de fondo). Español e inglés con las reglas por defecto de la sección 2. Tema claro, oscuro o del sistema. Textos solo en `.resx`. Las preferencias persisten y se aplican sin reiniciar la app. Los CA de resolución de idioma por defecto y persistencia van como `test`.

**003 hidden-storage-engine.** Servicio sin UI sobre una abstracción del sistema de archivos: ocultar un archivo (devuelve `FileId`), abrir, borrar físicamente y exportar. Esquema SQLite v1 con `FileId`, nombre original, extensión, MIME, tamaño, fechas, `FolderId` (nulo por ahora) y `DeletedUtc`. RN: formato del nombre en disco, `.nomedia`, atributo oculto, verificación de tamaño, fallo = original intacto, reconciliación de huérfanos al arrancar (archivos sin índice). CA como `test` con un sistema de archivos falso.

**004 pin-setup-unlock.** Primera ejecución: crear PIN y confirmarlo. Pantalla de bloqueo con teclado numérico. Verificador con sal. Bloqueo por intentos con los valores de la sección 2. Ninguna ruta accesible sin sesión desbloqueada. El PIN no se registra en logs. Textos literales de error en español e inglés. Incluye los estados: sin PIN, bloqueado, esperando y desbloqueado.

**005 auto-lock.** Política de bloqueo: pantalla apagada (Android), sesión bloqueada (Windows), paso a segundo plano con retardo configurable, e inactividad. Al volver se pide siempre el PIN. La política se prueba con reloj falso. La interfaz para configurarla llega en 019; aquí solo valores por defecto y almacenamiento.

**006 screen-privacy.** Android: bloquear capturas y la miniatura en recientes. Windows: excluir la ventana de la captura (mejor esfuerzo, documentar la limitación). Activado por defecto; el interruptor llega en 019.

**007 intrusion-log.** Registrar cada PIN fallido y cada biometría fallida (cancelar no cuenta): fecha UTC, tipo, número de intento. Tras desbloquear con éxito, aviso «Hubo N intentos fallidos desde el último acceso» con acceso al listado. Listado con borrado total y confirmación. Máximo 200 registros.

**008 biometric-unlock.** Android `BiometricPrompt`; Windows Hello. Se ofrece solo si el dispositivo lo soporta y está configurado. Opcional, nunca sustituye al PIN. Tras 5 fallos biométricos seguidos se exige el PIN. El interruptor llega en 019; aquí se ofrece tras crear el PIN. CA mayormente `manual`, con plataforma indicada.

**009 home-and-folders.** Cuadrícula con orden fijo: Usuario, Opciones, Papelera y después las carpetas por orden de creación. Usuario, Opciones y Papelera abren pantallas provisionales con título hasta sus specs. Crear, renombrar y eliminar carpetas (migración v2 del esquema). Eliminar pide confirmación con el texto literal «¿Eliminar la carpeta «X» y sus N archivos? Los archivos irán a la Papelera.»; los archivos se marcan con `DeletedUtc`. Estado vacío de la pantalla principal.

**010 import-files.** Botón central fijo al pie de la pantalla principal y dentro de cada carpeta. Selección múltiple desde la galería (fotos y videos) y desde el administrador de archivos (cualquier tipo). Destino: la carpeta actual o un selector de carpeta. Copiar → verificar → indexar; progreso con cancelación; resumen «N importados, M con error»; los fallidos quedan en origen. Nombre repetido en la misma carpeta: sufijo « (2)». Riesgo para el plan: obtener la URI nativa en Android, necesaria después para borrar el original.

**011 remove-originals-after-import.** Tras importar y verificar, eliminar los originales. Android: confirmación del sistema (una por lote); si se rechaza, lo importado queda y los originales no se tocan, con aviso. Windows: borrado directo, no a la Papelera de reciclaje. Ajuste «Eliminar originales al importar». Aviso en el primer uso: la app no puede borrar copias en la nube. Riesgo para el plan: API mínima de Android necesaria (proponer ADR si procede).

**012 folder-view-sort-rename.** Vista de cuadrícula con miniaturas (fotos y videos) y vista de lista. Ordenar por nombre o fecha, ascendente o descendente. Renombrar solo el nombre visible. Selección múltiple (base de las acciones en lote). Estados: vacío, cargando, error.

**013 media-viewer.** Foto: pantalla completa, zoom, deslizar entre archivos según el orden activo. Video: reproducir, pausar, barra de progreso, pantalla completa. Otros tipos: ficha con la opción de exportar. Al bloquear la app se cierra el visor y se borran los temporales. Riesgo para el plan: el reproductor de Windows depende de la extensión; probablemente haga falta una copia temporal con la extensión original, borrada al cerrar y al arrancar.

**014 trash.** Pantalla de Papelera con carpeta de origen y fecha de borrado. Acción «Eliminar» desde las carpetas (va a la papelera). Restaurar a la carpeta de origen (si ya no existe, se recrea con el mismo nombre). Eliminar definitivamente (archivo, miniatura e índice) con confirmación. Vaciar con confirmación. Purga automática al abrir la app según la retención.

**015 move-copy-files.** Mover o copiar una selección a otra carpeta. Copiar duplica el archivo físico con un GUID nuevo. Conflicto de nombres: sufijo « (2)».

**016 export.** Exportar la selección o una carpeta entera a una ubicación elegida por el usuario (selector de carpeta del sistema). Restaura nombre y extensión originales. Una carpeta se exporta como subdirectorio con su nombre. Progreso y cancelación. Opción «Eliminar de Vault tras exportar» desactivada por defecto y con confirmación. Sin ZIP.

**017 user-screen.** Pantalla Usuario: tema (claro, oscuro, sistema), color de fondo (paleta fija) e idioma, con efecto inmediato. Usa los servicios de la 002.

**018 app-icon-switch.** Solo Android. Elegir entre al menos 3 iconos incluidos en la app. Aviso de que el lanzador puede tardar o cerrar la app. En Windows la opción no se muestra.

**019 options-screen.** Interruptor de biometría; cambiar PIN (pide el actual y aplica las reglas de la 004); tiempos de bloqueo; bloqueo de capturas; eliminar originales al importar; retención de papelera; acceso al registro de intrusiones; «Acerca de» con el aviso de ocultación no cifrada.

**020 forgot-pin-reset.** Enlace «¿Olvidaste el PIN?» en la pantalla de bloqueo. No hay recuperación: la única salida es **restablecer Vault**, que borra índice, archivos, miniaturas y preferencias de seguridad. Doble confirmación con el texto literal de lo que se perderá. Tras restablecer, se vuelve a la creación de PIN.

## 5. Fuera de alcance global (backlog, sin spec ahora)

Foto del intruso, PIN señuelo, icono y nombre disfrazados, búsqueda, favoritos, estadísticas de almacenamiento, compartir hacia Vault desde otras apps, copia de seguridad, subcarpetas, notas de texto, iOS y cifrado real del contenido. Anótalos en `specs/roadmap.md` como «Futuro».

## 6. Procedimiento

1. **Diagnóstico y harness.** Resume los conflictos encontrados y muestra el diff propuesto de la sección 1. **Detente y espera mi aprobación.**
2. **Hoja de ruta.** Crea `specs/roadmap.md` con la tabla de la sección 3, las dependencias y el backlog.
3. **Specs.** Para cada ítem, en orden, crea `specs/features/NNN-nombre/spec.md` siguiendo `specs/templates/spec.md` y las reglas de redacción de `estructura.md` §5:
   - Estado `Borrador`; máximo unas 2 páginas; en español.
   - «Fuera de alcance» siempre relleno; «Depende de» relleno.
   - Valores exactos, sin términos vagos. Una regla (`RN-xx`), un comportamiento.
   - Cada `RN` tiene al menos un `CA-xx`; cada `CA` está marcado `test` o `manual` (con plataformas).
   - Criterios para los casos de error (vacío, inválido, límite exacto, cancelado, fallo de E/S).
   - Textos literales de interfaz en español **y** en inglés.
   - Prioriza criterios `test` escritos contra `Vault.Core`.
   - Pasa la lista de control de `estructura.md` §5.6.
   - «Preguntas abiertas»: solo lo que no se pueda resolver con los valores por defecto de este documento. No inventes valores: propón uno y márcalo.
4. **Informe final.** Tabla con las specs creadas, las preguntas abiertas que me tocan resolver, las decisiones que tomaste por defecto y los riesgos técnicos que pasan a los planes.

## 7. Restricciones

- Sin código de producción, sin `plan.md` ni `tasks.md`.
- Ninguna spec pasa a `Aprobada` sin mí.
- No hagas commit ni push. Revisa `git status` antes de cambiar o borrar archivos.
- Añade los archivos nuevos de `specs/` y `docs/` a `Vault.slnx`.
- No inventes paquetes, versiones ni rutas: verifícalos en el repo.
- Documentos en español; nombres de archivo y código en inglés.
- No renumeres specs, `RN` ni `CA` ya creados.
