# ADR-0002: Esquema de cifrado, formato v1

- **Estado**: Propuesta
- **Fecha**: 2026-12-02

## Contexto

Hay que cifrar entradas con una contraseña maestra, con salt y nonce únicos por registro, sin derivar el KDF lento en cada lectura y pudiendo cambiar de KDF o de contraseña sin volver a cifrar todo.

## Decisión

1. **Clave de cifrado de claves**: PBKDF2-HMAC-SHA256, 600.000 iteraciones, salt aleatorio de 32 bytes, salida de 32 bytes. Entrada: contraseña normalizada en Unicode NFC y codificada en UTF-8.
2. **Clave de datos**: 32 bytes aleatorios generados al crear el vault. Se guarda envuelta con AES-256-GCM bajo la clave del punto 1. Datos asociados: texto ASCII `vault:key:v1:pbkdf2-sha256:<iteraciones>:<salt en base64>`.
3. **Cada registro**: en cada cifrado, salt de 32 bytes y nonce de 12 bytes nuevos. Clave de registro = HKDF-SHA256(clave de datos, salt, info `vault:entry:v1`). AES-256-GCM con tag de 16 bytes. Datos asociados: ASCII `vault:entry:v1:<Id en formato N>`.
4. **Texto claro del registro**: JSON UTF-8 con `title`, `content`, `createdUtc`, `updatedUtc`.

Todo sale de `System.Security.Cryptography`.

## Consecuencias

- Cambiar contraseña o KDF solo vuelve a envolver la clave de datos.
- Los datos asociados impiden mover un ciphertext a otro `Id`. No detectan que se restaure una versión antigua de la fila ni que se borre una fila.
- Quien copie la base puede atacar la contraseña sin límite de intentos: la protección depende de la contraseña y del KDF.
- Quedan visibles el número de entradas y su tamaño aproximado.
- Perder la contraseña es perder los datos.

## Alternativas descartadas

- **Argon2id** (primera opción de OWASP, resiste mejor ataques con GPU): no está en las bibliotecas de .NET y exige un paquete de terceros (candidato revisado: `Konscious.Security.Cryptography.Argon2` 1.3.1, sin validar en Android ni Windows). Pendiente de decisión del usuario; si se elige, se actualiza este ADR antes de aprobar la spec que implemente el cifrado.
- Cifrar los registros directamente con la clave derivada: cambiar la contraseña obligaría a volver a cifrar todo.
- Cifrar la base completa (SQLCipher): dependencia nativa mayor y no cubre el diseño por registro.

## Fuentes

- [OWASP Password Storage Cheat Sheet](https://cheatsheetseries.owasp.org/cheatsheets/Password_Storage_Cheat_Sheet.html)
- [Cross-platform cryptography in .NET](https://learn.microsoft.com/en-us/dotnet/standard/security/cross-platform-cryptography)
