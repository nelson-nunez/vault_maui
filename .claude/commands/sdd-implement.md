---
description: Implementa la siguiente tarea pendiente de una spec
argument-hint: <número de spec>
---

Spec: $ARGUMENTS

1. Comprueba `Estado: Aprobada` y que existen `plan.md` y `tasks.md`.
2. Toma la primera tarea ☐. Lee `specs/constitution.md`, `docs/architecture.md` y `docs/conventions.md`.
3. Donde haya criterio de tipo `test`: primero el test, comprueba que falla, luego el código mínimo.
4. Compila para Windows y Android (comandos en `CLAUDE.md`) y ejecuta los tests.
5. Revisa `git status`, `git diff` y los archivos sin seguimiento contra la constitución. No hagas nada fuera de la spec.
6. Marca ☑ solo si la verificación pasó. Las comprobaciones manuales las confirma el usuario: no las des por hechas.
7. Con todas las tareas ☑ y cada `CA-xx` verificado, cambia la spec a `Implementada`.
8. Informa qué se hizo, qué archivos cambiaron y la siguiente tarea. No hagas commit ni push si el usuario no lo pide. Una tarea por ejecución.
