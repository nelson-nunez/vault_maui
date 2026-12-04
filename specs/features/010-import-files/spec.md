# 010 — Importar archivos

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 005, 009

## Problema y objetivo

El usuario necesita llevar fotos, videos y archivos a sus carpetas de Vault, sin riesgo para los originales.

## Alcance

**Dentro**
- Selección múltiple, destino, importación con progreso, cancelación y resumen.

**Fuera de alcance**
- Borrar originales (011), importar directorios enteros, compartir hacia Vault, cámara, miniaturas (012) y detección de duplicados por contenido.

## Reglas y validaciones

- **RN-01**: hay un botón «Importar» fijo al pie de la pantalla principal y de cada carpeta.
- **RN-02**: «Fotos y videos» abre la galería y admite selección múltiple.
- **RN-03**: «Archivos» abre el administrador de archivos del sistema y admite selección múltiple de cualquier tipo.
- **RN-04**: dentro de una carpeta, el destino es esa carpeta.
- **RN-05**: desde la principal se elige la carpeta de destino, con opción de crear una (reglas de 009).
- **RN-06**: cada archivo se importa con el motor de 003: copiar, verificar e indexar.
- **RN-07**: un fallo en un archivo no detiene los siguientes, y su original queda intacto.
- **RN-08**: cancelar detiene el lote; los ya importados se conservan y el archivo en curso no deja restos.
- **RN-09**: el bloqueo de la app cancela el lote como en RN-08.
- **RN-10**: un nombre visible repetido en la carpeta (nombre y extensión, sin distinguir mayúsculas) recibe « (2)», « (3)»…
- **RN-11**: en el nombre visible, cada carácter `\ / : * ? " < > |` se sustituye por `_`; un nombre vacío pasa a «archivo» / “file”.
- **RN-12**: el nombre visible, con sufijo incluido y sin extensión, no supera 100 caracteres; se recorta el nombre base.
- **RN-13**: el nombre original se conserva sin los cambios de RN-10 a RN-12.
- **RN-14**: con espacio insuficiente, el archivo cuenta como error.
- **RN-15**: cancelar el selector o la elección de destino no cambia nada.
- **RN-16**: los selectores cuentan como diálogo del sistema (005).
- **RN-17**: no se piden permisos de acceso amplio al almacenamiento.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Botón | Importar | Import |
| Orígenes | Fotos y videos · Archivos | Photos and videos · Files |
| Destino | Elige una carpeta | Choose a folder |
| Progreso | Importando {i} de {total} | Importing {i} of {total} |
| Botones | Cancelar · Cerrar | Cancel · Close |
| Resumen | {N} importados, {M} con error. | {N} imported, {M} failed. |
| Resumen cancelado | Importación cancelada. {N} importados, {M} con error. | Import canceled. {N} imported, {M} failed. |
| Selector | No se pudo abrir el selector. | The picker couldn't be opened. |

- Progreso: barra, contador y «Cancelar»; no permite navegar. Al terminar, resumen y «Cerrar».

## Seguridad y datos

Lee archivos externos elegidos por el usuario y escribe en la carpeta oculta y el índice. Nombres y rutas de origen no van a logs.

## Criterios de aceptación

- [ ] **CA-01** (test): Dados 3 orígenes y destino «A», cuando se importan, entonces hay 3 archivos en «A», los originales intactos y resumen 3 / 0. (RN-04, 06)
- [ ] **CA-02** (test): Dado un fallo de E/S, de tamaño o de espacio en el 2.º de 3, entonces el resumen es 2 / 1, sin restos del 2.º y con los 3 originales intactos. (RN-07, 14)
- [ ] **CA-03** (test): Dada una cancelación o un bloqueo durante el 2.º de 3, entonces queda 1 importado, sin `.tmp`, y los 3 originales. (RN-08, 09)
- [ ] **CA-04** (test): Dados «foto.jpg» y «foto (2).jpg», cuando se importa «FOTO.jpg», entonces su nombre visible es «FOTO (3).jpg» y el original «FOTO.jpg». (RN-10, 13)
- [ ] **CA-05** (test): Dado el nombre `a:b?.txt` o uno sin nombre base, entonces el visible es `a_b_.txt` o «archivo» / “file” según el idioma. (RN-11)
- [ ] **CA-06** (test): Dados nombres base de 100 y 101 caracteres y uno repetido de 100, entonces ningún visible supera 100. (RN-12)
- [ ] **CA-07** (test): Dado el flujo desde la principal, cuando se crea una carpeta al elegir destino, entonces recibe los archivos. (RN-05)
- [ ] **CA-08** (test): Dada una cancelación del selector o del destino, entonces índice y disco no cambian. (RN-15)
- [ ] **CA-09** (test): Dado un selector falso abierto, cuando la app pasa a segundo plano y vuelve, entonces el flujo continúa. (RN-16)
- [ ] **CA-10** (manual, Android y Windows): Dadas la principal y una carpeta, cuando se importan varios archivos desde ambos orígenes, entonces botón, selectores, progreso y resumen funcionan en los dos idiomas. (RN-01, 02, 03)
- [ ] **CA-11** (manual, Android): Dado el paquete Release, cuando se inspecciona, entonces no declara acceso amplio al almacenamiento. (RN-17)
- [ ] **CA-12** (manual, Android y Windows): Dado un video de 2 GB o más, cuando se importa, entonces la interfaz responde y termina sin quedarse sin memoria.

## Preguntas abiertas

- Ninguna.

## Riesgos para el plan

- En Android hay que obtener la URI nativa de cada selección: 011 la necesita para borrar el original.
- Archivos de proveedores en la nube que se descargan al leerlos.
