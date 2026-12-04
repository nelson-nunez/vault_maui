# 017 — Pantalla Usuario

- **Estado**: Borrador
- **Fecha**: 2026-12-03
- **Depende de**: 002, 009

## Problema y objetivo

El usuario necesita elegir la apariencia y el idioma. Se sustituye la pantalla provisional «Usuario».

## Alcance

**Dentro**
- Selección de tema, color de fondo e idioma.

**Fuera de alcance**
- Perfil, nombre o cuenta de usuario, icono de la app (018) y ajustes de protección (019).

## Reglas y validaciones

- **RN-01**: se puede elegir el tema `Sistema`, `Claro` u `Oscuro`.
- **RN-02**: se puede elegir uno de los 8 colores de 002.
- **RN-03**: se puede elegir el idioma «Español» o «English», cada uno escrito siempre en su idioma.
- **RN-04**: cada elección se aplica y guarda al instante, sin botón de confirmación.
- **RN-05**: al abrir, cada control muestra el valor vigente; sin idioma elegido, el resuelto.
- **RN-06**: el color seleccionado se indica con marca y nombre, no solo con color.
- **RN-07**: si no se puede guardar, se muestra un error y el control vuelve al valor anterior.

## Pantallas

| Texto | Español | Inglés |
|---|---|---|
| Título | Usuario | User |
| Tema | Tema · Sistema · Claro · Oscuro | Theme · System · Light · Dark |
| Color | Color de fondo | Background color |
| Idioma | Idioma | Language |
| Error | No se pudo guardar el cambio. | The change couldn't be saved. |

- Una sola pantalla con las tres secciones y navegación atrás. Los nombres de los colores son los de 002. Sin estados vacío ni de carga.

## Seguridad y datos

Solo las preferencias no sensibles de 002. Requiere sesión desbloqueada.

## Criterios de aceptación

- [ ] **CA-01** (test): Dado cada tema, cuando se elige, entonces el servicio lo recibe y persiste sin más acciones. (RN-01, 04)
- [ ] **CA-02** (test): Dada la lista de colores, entonces hay 8; al elegir uno queda marcado, con nombre, y persiste. (RN-02, 04, 06)
- [ ] **CA-03** (test): Dado el idioma inglés activo, entonces las opciones son «Español» y «English»; al elegir «Español» cambian los textos expuestos. (RN-03, 04)
- [ ] **CA-04** (test): Dadas preferencias guardadas o ninguna, cuando se abre, entonces los controles muestran las vigentes o resueltas. (RN-05)
- [ ] **CA-05** (test): Dado un almacén que falla, cuando se elige un valor, entonces hay error y se conserva el anterior. (RN-07)
- [ ] **CA-06** (manual, Android y Windows): Dada la pantalla, cuando se combinan temas, colores e idiomas, entonces el cambio es inmediato, el texto se lee en todas las combinaciones, persiste al reiniciar y el lector de pantalla anuncia la selección. (RN-04, 06)

## Preguntas abiertas

- Ninguna.
