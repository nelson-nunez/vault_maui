# 007 — Registro de intrusiones

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 004

## Problema y objetivo

El usuario no sabe si alguien intentó entrar. La app registra los intentos fallidos, avisa tras el siguiente acceso y permite revisarlos.

## Alcance

**Dentro**
- Registro de fallos, aviso, listado y borrado total.

**Fuera de alcance**
- Foto del intruso, ubicación, notificaciones, exportación del registro y borrado individual.
- Producir fallos biométricos (008) y el acceso desde Opciones (019).

## Reglas y validaciones

- **RN-01**: cada PIN fallido genera un registro.
- **RN-02**: cada biometría no reconocida genera un registro; cancelar no.
- **RN-03**: un registro tiene fecha UTC, tipo (PIN o biometría) y número de intento: 1 para el primer fallo desde el último desbloqueo, sumando ambos tipos.
- **RN-04**: se guardan como máximo 200 registros; al añadir el 201 se descarta el más antiguo.
- **RN-05**: tras desbloquear, si hubo N ≥ 1 fallos desde el último acceso, se muestra el aviso una sola vez; N puede superar 200.
- **RN-06**: un desbloqueo correcto reinicia N y no borra registros.
- **RN-07**: registros y N persisten al cerrar la app.
- **RN-08**: el listado se ordena del más reciente al más antiguo y muestra la fecha en hora local.
- **RN-09**: borrar el registro elimina todo y exige confirmación.
- **RN-10**: un fallo al escribir el registro no cambia el resultado del intento ni las esperas de 004.
- **RN-11**: un registro ilegible se aparta renombrado, sin borrarlo, y se empieza uno nuevo.
- **RN-12**: el registro no contiene PIN ni otros datos introducidos, y no modifica el esquema del índice.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Aviso (N = 1) | Hubo 1 intento fallido desde el último acceso. | There was 1 failed attempt since your last access. |
| Aviso (N > 1) | Hubo {N} intentos fallidos desde el último acceso. | There were {N} failed attempts since your last access. |
| Acciones | Ver registro · Cerrar | View log · Close |
| Título | Registro de intrusiones | Intrusion log |
| Fila | {fecha} · {tipo} · Intento {n} | {date} · {type} · Attempt {n} |
| Tipos | PIN · Biometría | PIN · Biometrics |
| Vacío | No hay intentos fallidos. | No failed attempts. |
| Borrar | Borrar registro | Clear log |
| Confirmación | ¿Borrar todo el registro? No se puede deshacer. | Clear the whole log? This can't be undone. |
| Botones | Borrar · Cancelar | Clear · Cancel |
| Error de lectura | No se pudo leer el registro. | The log couldn't be read. |
| Error de borrado | No se pudo borrar el registro. | The log couldn't be cleared. |

- Listado accesible desde el aviso. «Borrar registro» está desactivado si está vacío.

## Seguridad y datos

Fechas, tipo y número de intento, en el almacenamiento de la app. Sin datos de contenido.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un reloj falso, cuando fallan un PIN y una biometría, entonces hay dos registros con fecha UTC, tipo y números 1 y 2. (RN-01, 02, 03)
- [ ] **CA-02** (test): Dada una biometría cancelada, cuando termina, entonces no hay registro. (RN-02)
- [ ] **CA-03** (test): Dados 200 registros, cuando se añade otro, entonces hay 200 y falta el más antiguo. (RN-04)
- [ ] **CA-04** (test): Dados 250 fallos, cuando se desbloquea, entonces el aviso indica 250; en el siguiente desbloqueo sin fallos no hay aviso y los registros siguen. (RN-05, 06)
- [ ] **CA-05** (test): Dados 3 fallos, cuando se recrea el servicio, entonces registros y N se conservan. (RN-07)
- [ ] **CA-06** (test): Dados registros de distintas fechas, cuando se listan, entonces el orden es descendente y la fecha se convierte a la zona del proveedor de tiempo. (RN-08)
- [ ] **CA-07** (test): Dado el borrado, cuando se cancela, entonces no cambia nada; cuando se confirma, queda vacío; si falla, se conserva y hay error. (RN-09)
- [ ] **CA-08** (test): Dado un almacén que falla al escribir, cuando se introduce un PIN erróneo, entonces se rechaza y cuenta para la espera. (RN-10)
- [ ] **CA-09** (test): Dado un registro corrupto, cuando se añade un fallo, entonces el corrupto se conserva renombrado y el nuevo tiene 1 entrada. (RN-11)
- [ ] **CA-10** (test): Dado un PIN fallido, cuando se inspeccionan registro e índice, entonces el PIN no aparece y el esquema no cambió. (RN-12)
- [ ] **CA-11** (manual, Android y Windows): Dado un fallo previo, cuando se desbloquea, entonces aviso, listado, vacío y confirmación se ven en los dos idiomas.

## Preguntas abiertas

- Ninguna.
