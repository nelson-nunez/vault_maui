# 018 — Cambio de icono (Android)

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 017

## Problema y objetivo

El usuario quiere elegir entre varios iconos de Vault en su lanzador.

## Alcance

**Dentro**
- Elección entre 3 iconos incluidos en la app, solo en Android, desde la pantalla Usuario.

**Fuera de alcance**
- Windows, iconos o nombres disfrazados de otra app, iconos importados y cambio de nombre.

## Reglas y validaciones

- **RN-01**: en Android hay 3 iconos, variantes del icono de Vault: «Clásico» (por defecto), «Claro» y «Oscuro».
- **RN-02**: el nombre de la app es «Vault» con cualquier icono.
- **RN-03**: cambiar exige confirmar el aviso; cancelar no cambia nada.
- **RN-04**: el lanzador tiene siempre exactamente una entrada de Vault.
- **RN-05**: la elección persiste tras reiniciar la app y el dispositivo.
- **RN-06**: elegir el icono vigente no hace nada.
- **RN-07**: si el cambio falla, se conserva el anterior y se muestra un error.
- **RN-08**: en Windows la opción no se muestra.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Sección | Icono de la app | App icon |
| Iconos | Clásico · Claro · Oscuro | Classic · Light · Dark |
| Aviso | El lanzador puede tardar en mostrar el icono nuevo y la app puede cerrarse. | Your launcher may take a while to show the new icon, and the app may close. |
| Botones | Cambiar · Cancelar | Change · Cancel |
| Error | No se pudo cambiar el icono. | The icon couldn't be changed. |

- Sección en «Usuario» con vista previa de cada icono; el vigente se indica con marca y nombre.

## Seguridad y datos

Una preferencia no sensible. Sin permisos nuevos.

## Criterios de aceptación

Los `test` usan un cambiador de iconos falso.

- [ ] **CA-01** (test): Dada una instalación nueva, entonces hay 3 opciones y la vigente es «Clásico». (RN-01)
- [ ] **CA-02** (test): Dada la confirmación, cuando se cancela, no se llama al cambiador; al aceptar, se llama una vez y se guarda. (RN-03, 05)
- [ ] **CA-03** (test): Dado el icono vigente, cuando se elige, no hay aviso ni llamada. (RN-06)
- [ ] **CA-04** (test): Dado un cambiador que falla, entonces se conserva la elección anterior y hay error. (RN-07)
- [ ] **CA-05** (test): Dada una plataforma sin soporte, entonces la sección no está visible. (RN-08)
- [ ] **CA-06** (manual, Android): Dado cada icono, cuando se cambia, se reinician app y dispositivo y se actualiza la app, entonces hay una sola entrada llamada «Vault» con el icono elegido. (RN-02, 04, 05)
- [ ] **CA-07** (manual, Windows): Dada la pantalla Usuario, entonces no existe la sección. (RN-08)

## Preguntas abiertas

- Nombres y diseño de los 3 iconos: «Clásico», «Claro» y «Oscuro» son una propuesta; faltan los gráficos.

## Riesgos para el plan

- Comportamiento de los lanzadores al cambiar el componente de entrada: accesos directos perdidos o app cerrada.
- Interacción con el despliegue de depuración.
