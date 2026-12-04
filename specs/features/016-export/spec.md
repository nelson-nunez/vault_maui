# 016 — Exportar

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 005, 012, 013

## Problema y objetivo

El usuario debe poder sacar sus archivos de Vault con su nombre y extensión originales.

## Alcance

**Dentro**
- Exportar una selección, una carpeta o el archivo de la ficha; progreso; retirada opcional de Vault tras exportar.

**Fuera de alcance**
- ZIP, compartir con otras apps, exportar todo el vault de una vez y copia de seguridad.

## Reglas y validaciones

- **RN-01**: el destino se elige con el selector de carpeta del sistema; cancelarlo no cambia nada.
- **RN-02**: cada archivo se exporta con su nombre y extensión originales, aunque se haya renombrado en Vault.
- **RN-03**: los caracteres que el destino no admite se sustituyen por `_`.
- **RN-04**: no se sobrescribe nada: un nombre ocupado recibe « (2)», « (3)»…
- **RN-05**: una carpeta se exporta como subdirectorio con su nombre, aplicando RN-03 y RN-04.
- **RN-06**: se exportan solo archivos sin `DeletedUtc`.
- **RN-07**: cada salida se verifica por tamaño.
- **RN-08**: un fallo en un archivo elimina su salida parcial y no detiene los demás.
- **RN-09**: cancelar o bloquear detiene la exportación, elimina la salida parcial y conserva las completas.
- **RN-10**: «Eliminar de Vault tras exportar» está desactivada cada vez que se inicia una exportación.
- **RN-11**: activarla exige confirmación.
- **RN-12**: con ella, solo los archivos exportados y verificados van a la Papelera, al terminar el lote.
- **RN-13**: un lote cancelado o bloqueado no retira nada de Vault.
- **RN-14**: el selector cuenta como diálogo del sistema (005).
- **RN-15**: una carpeta sin archivos no se puede exportar.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Acción | Exportar · Exportar carpeta | Export · Export folder |
| Aviso | Los archivos exportados dejan de estar ocultos. | Exported files are no longer hidden. |
| Opción | Eliminar de Vault tras exportar | Delete from Vault after exporting |
| Confirmar | Los archivos exportados irán a la Papelera. ¿Continuar? | The exported files will go to the Trash. Continue? |
| Botones | Continuar · Cancelar | Continue · Cancel |
| Progreso | Exportando {i} de {total} | Exporting {i} of {total} |
| Resumen | {N} exportados, {M} con error. | {N} exported, {M} failed. |
| Cancelado | Exportación cancelada. {N} exportados, {M} con error. | Export canceled. {N} exported, {M} failed. |
| Sin acceso | No se puede escribir en esa carpeta. | That folder can't be written to. |
| Vacía | La carpeta está vacía. | The folder is empty. |

- Diálogo previo: aviso, opción y botones. Acciones desde la selección, el menú de carpeta y la ficha de 013.

## Seguridad y datos

Copia contenido fuera de Vault por acción explícita. Rutas de destino y nombres no van a logs. La carpeta elegida no se guarda.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un archivo renombrado, cuando se exporta, entonces sale con nombre, extensión y bytes originales. (RN-02, 07)
- [ ] **CA-02** (test): Dados nombres con caracteres no admitidos y repetidos en el lote o el destino, entonces se aplican `_` y sufijos sin sobrescribir. (RN-03, 04)
- [ ] **CA-03** (test): Dada una carpeta «Viajes» con 2 activos y 1 eliminado, y un destino que ya tiene «Viajes», entonces se crea «Viajes (2)» con 2 archivos. (RN-05, 06)
- [ ] **CA-04** (test): Dado un fallo o una salida truncada en el 2.º de 3, entonces el resumen es 2 / 1 y no queda parcial. (RN-07, 08)
- [ ] **CA-05** (test): Dada una cancelación o un bloqueo en el 2.º de 3 con la opción activada, entonces queda 1 salida completa y nada va a la Papelera. (RN-09, 13)
- [ ] **CA-06** (test): Dada una exportación nueva, la opción está desactivada; al activarla y cancelar la confirmación, sigue desactivada. (RN-10, 11)
- [ ] **CA-07** (test): Dada la opción confirmada y 1 fallo de 3, entonces 2 van a la Papelera y 1 queda en su carpeta. (RN-12)
- [ ] **CA-08** (test): Dado el selector cancelado, un destino sin permiso de escritura o una carpeta vacía, entonces no hay cambios y se muestra el texto que corresponda. (RN-01, 15)
- [ ] **CA-09** (test): Dado el selector abierto con retardo inmediato, cuando la app pierde el primer plano, entonces no se bloquea. (RN-14)
- [ ] **CA-10** (manual, Android y Windows): Dadas una selección y una carpeta, cuando se exportan a almacenamiento local y externo, entonces los archivos se abren con otras apps. (RN-01, 05)

## Preguntas abiertas

- Un archivo renombrado se exporta con el nombre original (RN-02): confirmar que no se prefiere el nombre visible.
- «Eliminar de Vault tras exportar»: se propone enviar a la Papelera, no borrar definitivamente.

## Riesgos para el plan

- Selector de carpeta y escritura en la ubicación elegida en cada plataforma.
