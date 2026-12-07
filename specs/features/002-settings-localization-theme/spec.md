# 002 — Preferencias, idioma y tema

- **Estado**: Aprobada
- **Fecha**: 2026-12-03
- **Depende de**: 001

## Problema y objetivo

La app necesita textos en español e inglés y apariencia configurable antes de crear pantallas. Se define el servicio que guarda y aplica idioma, tema y color de fondo.

## Alcance

**Dentro**
- Servicio de preferencias de idioma, tema y color de fondo.
- Recursos `AppResources.resx` (es) y `AppResources.en.resx`.
- Aplicación de los cambios sin reiniciar.

**Fuera de alcance**
- La pantalla para elegirlos (017).
- Otros idiomas, colores personalizados y fuentes configurables.

## Reglas y validaciones

- **RN-01**: sin idioma elegido, se usa el del sistema si es español o inglés, de cualquier región.
- **RN-02**: sin idioma elegido y con otro idioma del sistema, se usa inglés.
- **RN-03**: un idioma elegido (`es` o `en`) prevalece sobre el del sistema.
- **RN-04**: el tema es `Sistema` (por defecto), `Claro` u `Oscuro`.
- **RN-05**: el color de fondo es uno de los 8 de la tabla; por defecto, `Default`.
- **RN-06**: cada color tiene una variante clara y otra oscura, y se aplica la del tema efectivo.
- **RN-07**: las preferencias persisten al cerrar la app.
- **RN-08**: un valor guardado desconocido o ilegible se lee como el valor por defecto.
- **RN-09**: un cambio de preferencia se aplica a la interfaz sin reiniciar.
- **RN-10**: los textos de usuario están solo en los `.resx`, con las mismas claves en los dos archivos.
- **RN-11**: ningún valor de los `.resx` contiene «cifrad», «encriptad», «segur», «encrypt» ni «secur», sin distinguir mayúsculas. Única excepción: la clave del aviso de «Acerca de».

| Clave | Español | Inglés | Claro | Oscuro |
|---|---|---|---|---|
| Default | Predeterminado | Default | `#FFFFFF` | `#121212` |
| Gray | Gris | Gray | `#ECEFF1` | `#263238` |
| Blue | Azul | Blue | `#E3F2FD` | `#0D1B2A` |
| Green | Verde | Green | `#E8F5E9` | `#10231A` |
| Yellow | Amarillo | Yellow | `#FFFDE7` | `#26220D` |
| Orange | Naranja | Orange | `#FFF3E0` | `#2A1A0B` |
| Pink | Rosa | Pink | `#FCE4EC` | `#2A0F1A` |
| Purple | Violeta | Purple | `#F3E5F5` | `#1E1028` |

## Pantallas

- Ninguna nueva. La pantalla provisional usa el idioma, tema y color vigentes.

## Seguridad y datos

Preferencias no sensibles. Aquí no se guardan el PIN ni su verificador.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado un sistema en `es-AR` o `en-GB` sin idioma elegido, cuando se resuelve el idioma, entonces es `es` o `en` respectivamente. (RN-01)
- [ ] **CA-02** (test): Dado un sistema en `fr-FR` sin idioma elegido, cuando se resuelve, entonces es `en`. (RN-02)
- [ ] **CA-03** (test): Dado un sistema en `es-ES` e idioma elegido `en`, cuando se resuelve, entonces es `en`. (RN-03)
- [ ] **CA-04** (test): Dado un almacén vacío, cuando se leen las preferencias, entonces el tema es `Sistema` y el color `Default`. (RN-04, 05)
- [ ] **CA-05** (test): Dados idioma, tema y color guardados, cuando se crea un servicio nuevo sobre el mismo almacén, entonces devuelve los mismos valores. (RN-07)
- [ ] **CA-06** (test): Dado un valor guardado `xx` en idioma, tema o color, cuando se lee, entonces se devuelve el valor por defecto. (RN-08)
- [ ] **CA-07** (test): Dado un suscriptor, cuando cambia una preferencia, entonces recibe un aviso con el valor nuevo. (RN-09)
- [ ] **CA-08** (test): Dados los dos `.resx`, cuando se comparan, entonces tienen las mismas claves y ningún valor está vacío. (RN-10)
- [ ] **CA-09** (test): Dados los dos `.resx`, cuando se buscan los términos de RN-11, entonces solo puede contenerlos la clave exceptuada. (RN-11)
- [ ] **CA-10** (test): Dada la paleta, cuando se enumera, entonces contiene los 8 colores de la tabla con sus dos variantes. (RN-05, 06)
- [ ] **CA-11** (manual, Android y Windows): Dada la app abierta, cuando cambian idioma, tema y color, entonces la pantalla visible se actualiza sin reiniciar. (RN-06, 09)
- [ ] **CA-12** (manual, Android y Windows): Dado el tema `Sistema`, cuando cambia el tema del sistema, entonces la app cambia con él, incluida la variante del color.

## Preguntas abiertas

- Ninguna. Resueltas por el usuario el 2026-12-07:
  - Colores: se adopta la paleta de la tabla con sus valores.
  - Idioma: solo «Español» y «English»; elegido uno, no hay opción para volver a «Sistema».
