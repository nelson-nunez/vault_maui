# Constitución de Vault

Principios no negociables. Una spec que necesite romper uno requiere antes cambiar este documento, con un ADR y la aprobación del usuario.

## 1. Privacidad y offline-first

- Todo funciona sin conexión. La app no envía datos: sin backend, telemetría, analítica ni anuncios.
- No se declaran permisos de red ni otros que una spec aprobada no necesite.
- Los datos del vault no entran en copias de seguridad automáticas del sistema operativo.

## 2. Ocultación y honestidad sobre sus límites

- El contenido **se oculta, no se cifra** (ADR-0002). Los archivos se guardan sin transformar en el almacenamiento de datos de la app, con nombres que no revelan su origen. El índice de metadatos está en claro.
- Protege frente al acceso casual desde la galería o el explorador de archivos. En Android, además, frente a otras apps.
- **No** protege frente a root o administrador, acceso físico con herramientas ni análisis forense. En Windows tampoco frente a otros programas o personas que usen la misma cuenta de usuario.
- Ningún texto de la app ni de su descripción dice «cifrado», «encriptado» ni «seguro», ni sus equivalentes en inglés. Se usa «oculto» y «privado». Única excepción: el aviso de «Acerca de» puede decir que los archivos **no** están cifrados.
- La app informa de estos límites en «Acerca de».

**Prohibido**: presentar la ocultación como cifrado, y simular cifrado con transformaciones propias (XOR, cabeceras alteradas y similares). Cifrar el contenido exige cambiar este principio y un ADR.

## 3. PIN y datos sensibles

- El PIN nunca se persiste. Solo se guarda un verificador con salt aleatorio y hash lento, en `SecureStorage`. Nunca en `Preferences`, archivos ni base de datos.
- El salt sale de `RandomNumberGenerator` y la comparación es de tiempo constante. Sin algoritmos propios.
- El PIN controla el acceso a la interfaz. No es la clave de ningún dato.
- Nada sensible en logs, mensajes de excepción ni informes de fallos: ni PIN, ni verificador, ni nombres originales de archivos o carpetas, ni rutas de origen o destino, ni contenido.
- Los nombres de archivo dentro de la carpeta oculta no derivan del nombre original.

## 4. Exposición en uso

- Sin sesión desbloqueada no hay ninguna pantalla con contenido accesible.
- El vault se bloquea al pasar a segundo plano (de inmediato por defecto, o tras el retardo que elija el usuario, máximo 5 minutos), al apagarse la pantalla o bloquearse la sesión del sistema, y tras un periodo de inactividad. Bloquear cierra las pantallas con contenido y descarta los datos cargados.
- Abrir un selector o diálogo del sistema lanzado por la app no cuenta como paso a segundo plano. La pantalla apagada, la sesión bloqueada y la inactividad siguen bloqueando.
- Los intentos fallidos de desbloqueo se limitan con esperas que persisten al cerrar la app.
- La biometría es opcional y nunca sustituye al PIN.
- Las copias temporales de contenido se crean solo si son imprescindibles, dentro del almacenamiento de la app, y se borran al cerrar su uso, al bloquear y al arrancar.
- Las pantallas se protegen contra capturas donde la plataforma lo permita. Activado por defecto; solo el usuario lo desactiva.

## 5. Integridad de los datos

- No hay recuperación de PIN, y la app lo advierte antes de crearlo.
- Un error, una migración o una operación cancelada nunca destruye datos: si algo no se puede leer, no se sobrescribe ni se borra.
- Un original solo se borra después de copiarlo, verificar la copia y registrarla en el índice.
- Los datos solo se destruyen por una acción explícita y confirmada del usuario, o por un ajuste de retención o de importación que la app muestra y el usuario puede cambiar.
- Si el verificador del PIN falta o no se puede leer y existen datos, no se crea un PIN nuevo sobre ellos sin un restablecimiento confirmado.
- La app advierte de que los datos se pierden al desinstalarla.

## 6. Simplicidad

- La solución más pequeña que cumpla la spec. Cada dependencia nueva se justifica en el plan y se revisa con `dotnet list <proyecto> package --vulnerable --include-transitive`.
- No se suprimen avisos de vulnerabilidad sin un ADR aprobado.
