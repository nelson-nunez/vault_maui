# ADR-0002: Almacenamiento oculto sin cifrado

- **Estado**: Aceptada
- **Fecha**: 2026-12-03

## Contexto

El producto pasa de entradas de texto cifradas a fotos, videos y archivos organizados en carpetas. La decisión de producto es ocultarlos, sin cifrarlos, protegidos en la interfaz por un PIN.

## Decisión

1. **Carpeta oculta**: `FileSystem.AppDataDirectory/.vault/`, con un archivo `.nomedia` y, en Windows, atributo oculto.
2. **Archivo**: copia sin transformar. Nombre: GUID de 32 caracteres hexadecimales y extensión `.dat`.
3. **Índice**: SQLite en claro con nombre original, extensión, MIME, tamaño, fechas, carpeta lógica y estado de papelera. Versión de esquema con `PRAGMA user_version`.
4. **Carpetas**: lógicas, solo en el índice. Sin subcarpetas.
5. **Integridad**: copiar → verificar tamaño → registrar en el índice → solo entonces borrar el original.
6. **Exportación**: restaura nombre y extensión originales.
7. **PIN**: en `SecureStorage`, solo un verificador versionado: PBKDF2-HMAC-SHA256, 600.000 iteraciones, salt aleatorio de 32 bytes y salida de 32 bytes, con `System.Security.Cryptography`.

## Consecuencias

- Sin coste de cifrado al importar, ver y exportar, y sin pérdida de datos por una clave olvidada.
- Quien acceda a la carpeta puede leer los archivos (renombrándolos) y el índice completo. El PIN no lo impide.
- En Windows sin empaquetar, la carpeta es accesible a cualquier programa del mismo usuario, y quitar la app no borra los datos por sí solo.
- Un PIN de 4 a 8 dígitos se puede probar entero si se extrae el verificador. El hash lento solo lo encarece.
- Verificar el tamaño detecta copias truncadas, no cambios de contenido del mismo tamaño.
- Añadir cifrado más adelante exige otro ADR y una migración que reescriba los archivos; la versión de esquema permite detectarlo.

## Alternativas descartadas

- Ofuscar los bytes (XOR, cabeceras alteradas): aparenta una protección que no existe.
- Guardar en almacenamiento compartido en carpetas con punto: visible para otras apps y exploradores.
- Carpetas reales en disco: revelan la organización y complican mover y renombrar.
