# Convenciones

## Código

- Código y nombres en inglés; documentos en español; textos de usuario en español e inglés.
- `Nullable` activado, sin advertencias nuevas.
- Sufijos: `XxxPage`, `XxxViewModel`, `IXxxService` / `XxxService`. Métodos asíncronos terminan en `Async` y reciben `CancellationToken` si hacen I/O.
- Un tipo público por archivo; namespace igual a la carpeta; namespaces de archivo (`namespace X;`).
- Legibilidad antes que brevedad: nombres completos, un paso por línea, métodos con una sola intención.
- XAML con bindings compilados (`x:DataType`).
- Fechas en UTC mediante `TimeProvider`.
- El hash del PIN y el acceso a disco no bloquean el hilo de UI.
- Los archivos se copian por flujos, sin cargarlos enteros en memoria.

## Errores

- Fallos esperables (PIN incorrecto, validación) se devuelven como resultado, no como excepción.
- Fallos de integridad o de almacenamiento lanzan excepciones propias. No se capturan para ignorarlos.
- El usuario ve un mensaje comprensible, sin detalles internos. El log registra tipo de error e identificadores, nunca datos (constitución §3).

## Accesibilidad

- Todo control sin texto visible tiene `SemanticProperties.Description`; los títulos, `SemanticProperties.HeadingLevel`.
- Cada `Entry` y `Editor` tiene etiqueta visible. Los errores se muestran como texto y se anuncian con `SemanticScreenReader.Announce`.
- El color nunca es el único indicador. Colores solo desde `Resources/Styles/Colors.xaml`, con modo claro y oscuro.

## Localización

- Textos de usuario en `Vault.Core/Resources/Strings/`: `AppResources.resx` (español, recurso neutro) y `AppResources.en.resx` (inglés). Sin literales en XAML ni en ViewModels.
- Idioma por defecto: el del sistema si es español o inglés; si no, inglés.
- En XAML, los textos se enlazan al `Localizer` para que cambien de idioma sin reiniciar: `{Binding [Clave], Source={StaticResource Localizer}, x:DataType=services:Localizer}`. En ViewModels, se piden al `Localizer` inyectado y se vuelven a notificar cuando cambia.
- Todo texto nuevo se añade en los dos idiomas. Un test comprueba que ambos archivos tienen las mismas claves.
- Vocabulario según constitución §2.
- Añadir idiomas está fuera de alcance, pero no debe requerir cambiar código.

## Tests

- xUnit en `Vault.Tests`, nombres `Method_Scenario_Result`. Cada criterio `CA-xx` automatizable tiene al menos un test.
- Se testea: motor de almacenamiento (con sistema de archivos falso), índice y migraciones (con SQLite real en un archivo temporal), PIN, sesión, bloqueo (con `TimeProvider` falso) y ViewModels. Dobles escritos a mano.
- Tests de integridad obligatorios: copia incompleta o de tamaño distinto, fallo de E/S en cada paso de la importación, cancelación y huérfanos. En todos, el original queda intacto.
- Verificador del PIN: PIN correcto, incorrecto, salt distinto en cada creación y comprobación de que el PIN no se persiste.
- No se testea con xUnit: XAML, renderizado ni código de `Platforms/`. Se comprueba a mano y se anota en `tasks.md` plataforma, pasos y resultado.
