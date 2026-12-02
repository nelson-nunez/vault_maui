# Convenciones

## Código

- Código y nombres en inglés; documentos y textos de usuario en español.
- `Nullable` activado, sin advertencias nuevas.
- Sufijos: `XxxPage`, `XxxViewModel`, `IXxxService` / `XxxService`. Métodos asíncronos terminan en `Async` y reciben `CancellationToken` si hacen I/O.
- Un tipo público por archivo; namespace igual a la carpeta; namespaces de archivo (`namespace X;`).
- Legibilidad antes que brevedad: nombres completos, un paso por línea, métodos con una sola intención.
- XAML con bindings compilados (`x:DataType`).
- Fechas en UTC mediante `TimeProvider`.
- El KDF y el acceso a disco no bloquean el hilo de UI.

## Errores

- Fallos esperables (contraseña incorrecta, validación) se devuelven como resultado, no como excepción.
- Fallos de integridad o de almacenamiento lanzan excepciones propias. No se capturan para ignorarlos.
- El usuario ve un mensaje comprensible, sin detalles internos. El log registra tipo de error e identificadores, nunca datos (constitución §3).

## Accesibilidad

- Todo control sin texto visible tiene `SemanticProperties.Description`; los títulos, `SemanticProperties.HeadingLevel`.
- Cada `Entry` y `Editor` tiene etiqueta visible. Los errores se muestran como texto y se anuncian con `SemanticScreenReader.Announce`.
- El color nunca es el único indicador. Colores solo desde `Resources/Styles/Colors.xaml`, con modo claro y oscuro.

## Localización

- Textos de usuario en `Vault.Core/Resources/Strings/AppResources.resx` (español, idioma por defecto). Sin literales en XAML ni en ViewModels.
- Añadir idiomas está fuera de alcance, pero no debe requerir cambiar código.

## Tests

- xUnit en `Vault.Tests`, nombres `Method_Scenario_Result`. Cada criterio `CA-xx` automatizable tiene al menos un test.
- Se testea: cifrado, KDF, repositorio (con SQLite real en un archivo temporal), sesión, bloqueo (con `TimeProvider` falso) y ViewModels. Dobles escritos a mano.
- Vectores de prueba tomados de la fuente oficial y citados en el test: AES-GCM (NIST CAVP), PBKDF2-HMAC-SHA256 (RFC 7914 §11), HKDF-SHA256 (RFC 5869, apéndice A).
- Casos negativos obligatorios en cripto: contraseña errónea, ciphertext, tag, nonce o datos asociados alterados.
- No se testea con xUnit: XAML, renderizado ni código de `Platforms/`. Se comprueba a mano y se anota en `tasks.md` plataforma, pasos y resultado.
