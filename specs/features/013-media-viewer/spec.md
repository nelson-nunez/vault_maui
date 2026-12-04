# 013 — Visor de fotos y videos

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 005, 012

## Problema y objetivo

El usuario necesita ver sus fotos y videos sin sacarlos de Vault.

## Alcance

**Dentro**
- Visor de fotos y videos, ficha para otros tipos y gestión de temporales.

**Fuera de alcance**
- Editar, rotar, compartir, abrir con otra app, presentación automática, audio en segundo plano y exportar (016).

## Reglas y validaciones

- **RN-01**: abrir un archivo muestra el visor según su tipo MIME: foto (`image/*`), video (`video/*`) o ficha (el resto).
- **RN-02**: se avanza y retrocede entre todos los archivos de la carpeta según el orden activo; en los extremos no se da la vuelta.
- **RN-03**: una foto se muestra ajustada a la pantalla y admite zoom de 1× a 5×; doble toque o doble clic alterna 1× y 2,5×.
- **RN-04**: con zoom mayor que 1×, arrastrar desplaza la foto y no cambia de archivo.
- **RN-05**: cambiar de archivo restablece el zoom a 1×.
- **RN-06**: un video empieza detenido y permite reproducir, pausar, mover la barra de progreso y alternar pantalla completa.
- **RN-07**: cambiar de archivo o cerrar detiene la reproducción.
- **RN-08**: una copia temporal se crea solo si la plataforma la necesita, dentro del almacenamiento de la app.
- **RN-09**: cada temporal se borra al cerrar su uso.
- **RN-10**: al bloquear se cierra el visor y se borran los temporales.
- **RN-11**: al arrancar se borran los temporales restantes.
- **RN-12**: un archivo no disponible o no reproducible muestra un error y permite seguir navegando.
- **RN-13**: ver un archivo no lo modifica.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Controles | Cerrar · Anterior · Siguiente | Close · Previous · Next |
| Video | Reproducir · Pausar · Pantalla completa | Play · Pause · Full screen |
| Ficha | Tipo · Tamaño · Importado el | Type · Size · Imported on |
| Sin vista | Este tipo de archivo no se puede ver en Vault. | This type of file can't be viewed in Vault. |
| No disponible | El archivo no está disponible. | The file isn't available. |
| No reproducible | No se puede mostrar este archivo. | This file can't be displayed. |

- Foto y video: fondo negro, nombre visible y controles que se ocultan y reaparecen al tocar. Deslizar (Android); flechas del teclado y en pantalla (Windows); Escape cierra.
- Ficha: nombre visible, extensión, tipo, tamaño y fecha. La acción de exportar la añade 016.

## Seguridad y datos

Los temporales contienen el contenido en claro: viven solo dentro del almacenamiento de la app. Sus rutas no van a logs.

## Criterios de aceptación

- [ ] **CA-01** (test): Dados `image/jpeg`, `video/mp4` y `application/pdf`, cuando se abren, entonces se elige foto, video y ficha. (RN-01)
- [ ] **CA-02** (test): Dado el orden por nombre descendente, cuando se avanza y retrocede, entonces sigue ese orden y en los extremos no cambia. (RN-02)
- [ ] **CA-03** (test): Dado un zoom pedido de 0,5× o 8×, entonces queda en 1× o 5×; con 2× arrastrar no cambia de archivo; al cambiar vuelve a 1×. (RN-03, 04, 05)
- [ ] **CA-04** (test): Dado un reproductor falso, cuando se abre, está detenido; al cambiar o cerrar tras reproducir, se detiene. (RN-06, 07)
- [ ] **CA-05** (test): Dada una plataforma que requiere temporal, cuando se abre, existe dentro de la carpeta de temporales; si no lo requiere, no se crea. (RN-08)
- [ ] **CA-06** (test): Dado un temporal, cuando se cierra, se cambia de archivo o se bloquea, entonces desaparece y, al bloquear, el visor se cierra. (RN-09, 10)
- [ ] **CA-07** (test): Dados temporales previos, cuando arranca la app, entonces se borran y los `.vault/*.dat` quedan intactos. (RN-11, 13)
- [ ] **CA-08** (test): Dado un archivo no disponible o un reproductor con error, entonces se expone el error y «Siguiente» funciona. (RN-12)
- [ ] **CA-09** (test): Dado un temporal que no se puede borrar, cuando se bloquea, entonces el bloqueo se completa y se reintenta en el siguiente arranque. (RN-10, 11)
- [ ] **CA-10** (manual, Android y Windows): Dadas fotos grandes, un MP4 y un PDF, cuando se usan zoom, deslizamiento, controles y pantalla completa, entonces funcionan y durante la reproducción no salta la inactividad. (RN-03, 06)

## Preguntas abiertas

- Se propone zoom máximo 5×, doble toque a 2,5× y video sin reproducción automática.

## Riesgos para el plan

- El reproductor de Windows depende de la extensión: probablemente haga falta un temporal con la extensión original.
- Formatos de foto y video soportados por cada plataforma; memoria con fotos muy grandes.
