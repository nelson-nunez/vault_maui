# 011 — Eliminar originales tras importar

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 010

## Problema y objetivo

Mientras el original siga en la galería o el explorador, el archivo no está oculto. Tras importar y verificar, la app puede eliminar los originales.

## Alcance

**Dentro**
- Borrado de originales en Android y Windows, su ajuste y el aviso de primer uso.

**Fuera de alcance**
- El interruptor (019), copias en la nube, otras copias del archivo y borrado forense del espacio.

## Reglas y validaciones

- **RN-01**: «Eliminar originales al importar» está activado por defecto y persiste.
- **RN-02**: antes de la primera importación se muestra el aviso; el usuario elige eliminar o conservar y esa elección fija el ajuste.
- **RN-03**: cerrar el aviso sin elegir cancela la importación, y el aviso vuelve a mostrarse.
- **RN-04**: solo se eliminan originales de archivos copiados, verificados e indexados.
- **RN-05**: el borrado ocurre al terminar el lote completo.
- **RN-06**: un lote cancelado o interrumpido por bloqueo no elimina ningún original.
- **RN-07**: un original cuyo tamaño cambió desde la copia no se elimina.
- **RN-08**: en Android se pide una sola confirmación del sistema por lote.
- **RN-09**: si se rechaza, lo importado se conserva, los originales no se tocan y se avisa.
- **RN-10**: en Windows se borran directamente, sin pasar por la Papelera de reciclaje.
- **RN-11**: un original que no se puede eliminar se conserva y se cuenta en el resumen.
- **RN-12**: con el ajuste desactivado no se intenta eliminar ni se pide confirmación.
- **RN-13**: la confirmación del sistema cuenta como diálogo del sistema (005).

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Aviso | Tras importar, Vault puede eliminar los originales de forma definitiva. No puede borrar las copias en la nube ni en otros lugares. | After importing, Vault can permanently delete the originals. It can't delete copies in the cloud or anywhere else. |
| Botones | Eliminar originales · Conservar originales | Delete originals · Keep originals |
| Rechazo | No se eliminaron los originales. Los archivos importados siguen en Vault. | The originals weren't deleted. The imported files are still in Vault. |
| Fallos | {K} originales no se pudieron eliminar. | {K} originals couldn't be deleted. |

- Los mensajes de rechazo y de fallos se añaden al resumen de 010.

## Seguridad y datos

Destruye originales externos según un ajuste mostrado al usuario (constitución §5). Preferencias: el ajuste y si el aviso ya se respondió. Las rutas no van a logs.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un almacén vacío, entonces el ajuste está activado; el valor elegido persiste. (RN-01)
- [ ] **CA-02** (test): Dada la primera importación, cuando se elige cada botón o se cierra, entonces el ajuste queda activado, desactivado, o la importación no empieza y el aviso reaparece. (RN-02, 03)
- [ ] **CA-03** (test): Dados 3 archivos con 1 fallo, cuando termina el lote, entonces se pide eliminar solo los otros 2, en una única petición posterior a la última verificación. (RN-04, 05, 08)
- [ ] **CA-04** (test): Dada una cancelación o un bloqueo, entonces no hay petición de borrado. (RN-06)
- [ ] **CA-05** (test): Dado un original que cambió de tamaño, entonces no se incluye y cuenta en K. (RN-07, 11)
- [ ] **CA-06** (test): Dado un eliminador falso que responde «rechazado», entonces originales e importados se conservan y se muestra el texto. (RN-09)
- [ ] **CA-07** (test): Dado un fallo al eliminar 1 de 3, entonces se eliminan 2, K = 1 y el índice no cambia. (RN-11)
- [ ] **CA-08** (test): Dado el ajuste desactivado, entonces el eliminador no se llama. (RN-12)
- [ ] **CA-09** (test): Dada la confirmación abierta con retardo inmediato, cuando la app pierde el primer plano, entonces no se bloquea. (RN-13)
- [ ] **CA-10** (manual, Android): Dados un lote de fotos y otro de documentos, cuando se acepta y se rechaza la confirmación, entonces se cumplen RN-08 y RN-09; se anota la versión de Android.
- [ ] **CA-11** (manual, Windows): Dado un lote importado, cuando termina, entonces los originales no están en su carpeta ni en la Papelera de reciclaje; uno de solo lectura o en uso cumple RN-11. (RN-10)

## Preguntas abiertas

- Versiones de Android sin confirmación por lote: se propone conservar los originales y mostrar el aviso de rechazo. Si obliga a subir el mínimo (hoy API 21), requiere un ADR.
- Documentos de «Archivos» que el sistema no incluya en esa confirmación: se propone una sola confirmación propia de la app por lote, con el texto «¿Eliminar {N} originales?» / “Delete {N} originals?”.

## Riesgos para el plan

- API mínima de Android para la confirmación por lote.
- Orígenes que no permiten borrar (solo lectura, nube).
