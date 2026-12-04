# 006 — Protección ante capturas

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 004

## Problema y objetivo

Capturas, grabaciones y la miniatura de recientes pueden mostrar contenido oculto. La app las bloquea donde la plataforma lo permite.

## Alcance

**Dentro**
- Bloqueo de capturas en Android y Windows y su preferencia.

**Fuera de alcance**
- El interruptor (019), fotos hechas con otra cámara y detección de intentos de captura.

## Reglas y validaciones

- **RN-01**: el bloqueo de capturas está activado por defecto.
- **RN-02**: la preferencia persiste y solo la cambia el usuario; un valor ilegible se lee como activado.
- **RN-03**: con el bloqueo activado se aplica a todas las pantallas y ventanas de la app, incluidas la de PIN y los diálogos propios.
- **RN-04**: en Android se impiden capturas y grabación, y recientes no muestra el contenido.
- **RN-05**: en Windows la ventana se excluye de la captura en la medida en que el sistema lo permita.
- **RN-06**: un cambio de la preferencia se aplica sin reiniciar.
- **RN-07**: si la plataforma no puede aplicar el bloqueo, la app sigue funcionando y registra el tipo de error.
- **RN-08**: la limitación de Windows queda documentada con el texto de la tabla, que muestra 019.

## Pantallas

- Ninguna nueva.

| Texto | Español | Inglés |
|---|---|---|
| Limitación Windows | En Windows el bloqueo de capturas puede no funcionar con todos los programas. | On Windows, screenshot blocking may not work with every program. |

## Seguridad y datos

Una preferencia booleana. Aplica la constitución §4.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un almacén vacío o con valor ilegible, cuando se lee la preferencia, entonces está activada. (RN-01, 02)
- [ ] **CA-02** (test): Dada la preferencia desactivada, cuando se recrea el servicio, entonces sigue desactivada. (RN-02)
- [ ] **CA-03** (test): Dado un protector de pantalla falso, cuando arranca la app y cuando cambia la preferencia, entonces recibe el estado vigente cada vez. (RN-06)
- [ ] **CA-04** (test): Dado un protector que falla, cuando se aplica, entonces no se propaga la excepción y se registra su tipo sin datos. (RN-07)
- [ ] **CA-05** (test): Dados los `.resx`, cuando se busca el texto de la limitación, entonces existe en los dos idiomas. (RN-08)
- [ ] **CA-06** (manual, Android): Dado el valor por defecto, cuando se intenta capturar o grabar en la pantalla de PIN, en una interior y en un diálogo, entonces el sistema lo impide o sale en negro, y recientes no muestra contenido. (RN-03, 04)
- [ ] **CA-07** (manual, Windows): Dado el valor por defecto, cuando se captura con Recortes y con Impr Pant, entonces la ventana no aparece o sale en negro; se anotan las versiones probadas. (RN-03, 05)
- [ ] **CA-08** (manual, Android y Windows): Dada la preferencia desactivada, cuando se captura, entonces la app aparece en la imagen. (RN-06)

## Preguntas abiertas

- Ninguna.

## Riesgos para el plan

- El comportamiento en Windows depende de la versión del sistema (mínimo declarado 10.0.17763).
- Diálogos y ventanas secundarias pueden necesitar la protección por separado.
