# Constitución de Vault

Principios no negociables. Una spec que necesite romper uno requiere antes cambiar este documento, con un ADR y la aprobación del usuario.

## 1. Privacidad y offline-first

- Todo funciona sin conexión. La app no envía datos: sin backend, telemetría, analítica ni anuncios.
- No se declaran permisos de red ni otros que una spec aprobada no necesite.
- Los datos del vault no entran en copias de seguridad automáticas del sistema operativo.

## 2. Criptografía

- Cifrado autenticado: **AES-256-GCM** con tag de 128 bits y nonce de 96 bits.
- La contraseña maestra pasa por un KDF con salt aleatorio: PBKDF2-HMAC-SHA256 con 600.000 iteraciones como mínimo, o Argon2id con 19 MiB, t=2, p=1 como mínimo (ver ADR-0002).
- Cada registro usa **salt y nonce aleatorios nuevos en cada cifrado**, también al editar.
- Aleatoriedad solo con `RandomNumberGenerator`.
- Todo dato cifrado lleva versión de formato y parámetros suficientes para migrarlo.
- Si la autenticación falla, no se devuelve ningún dato parcial.

**Prohibido**: algoritmos o protocolos propios, ECB, cifrado sin autenticación, reutilizar nonces, claves o salts escritos en el código, `System.Random` para fines criptográficos, desactivar o debilitar parámetros para que un test vaya más rápido en producción.

## 3. Secretos

- La contraseña maestra nunca se persiste. La clave derivada tampoco.
- La clave de datos solo se persiste cifrada (envuelta).
- Cualquier secreto que deba persistirse utilizable (por ejemplo, para biometría) va en `SecureStorage`. Nunca en `Preferences`, archivos ni base de datos en claro.
- Nada sensible en logs, mensajes de excepción, informes de fallos ni nombres de archivo: ni contraseñas, ni claves, ni títulos, ni contenido.

## 4. Exposición en uso

- El vault se bloquea al pasar a segundo plano y tras un periodo de inactividad. Bloquear descarta la clave y los datos descifrados.
- Los buffers (`byte[]`, `char[]`) con material sensible se borran con `CryptographicOperations.ZeroMemory` en cuanto dejan de usarse. Límite conocido: los `string` de la UI no se pueden borrar de memoria.
- La biometría es opcional y nunca sustituye a la contraseña maestra.
- Si la app copia contenido sensible al portapapeles, lo limpia pasado un plazo.
- Las pantallas con contenido sensible se protegen contra capturas donde la plataforma lo permita.

## 5. Integridad de los datos

- No hay recuperación de contraseña, y la app lo advierte antes de crear el vault.
- Una migración o un error nunca destruye datos: si algo no se puede leer, no se sobrescribe.

## 6. Simplicidad

- La solución más pequeña que cumpla la spec. Cada dependencia nueva se justifica en el plan y se revisa con `dotnet list <proyecto> package --vulnerable --include-transitive`.
- No se suprimen avisos de vulnerabilidad sin un ADR aprobado.
