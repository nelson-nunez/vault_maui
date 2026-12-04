# ADR-0001: Biblioteca `Vault.Core` separada de la app

- **Estado**: Aceptada
- **Fecha**: 2026-12-02

## Contexto

`Vault/Vault.csproj` solo tiene targets de plataforma. Un proyecto de tests `net10.0` no puede referenciarlo, y los servicios de almacenamiento, PIN y bloqueo y los ViewModels deben probarse con xUnit.

## Decisión

Tres proyectos: `Vault` (app MAUI), `Vault.Core` (biblioteca `net10.0` con `Models`, `Services` y `ViewModels`, sin referencia a MAUI) y `Vault.Tests` (xUnit, `net10.0`).

## Consecuencias

- Los tests corren sin emulador ni workloads de plataforma.
- Todo uso de MAUI desde un ViewModel necesita una interfaz.
- El almacenamiento y el verificador del PIN se prueban en el runtime de escritorio; el comportamiento en cada plataforma se verifica a mano.

## Alternativas descartadas

- Añadir `net10.0` a los targets de la app: obliga a excluir código MAUI con condiciones en el `.csproj`.
- Enlazar archivos sueltos en el proyecto de tests: frágil.
- Un proyecto por capa: sobra para el tamaño de la app.
