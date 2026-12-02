---
description: Escribe el plan técnico de una spec aprobada (cómo)
argument-hint: <número de spec>
---

Spec: $ARGUMENTS

1. Comprueba que `spec.md` dice `Estado: Aprobada`. Si no, detente.
2. Lee `specs/constitution.md`, `docs/architecture.md`, `docs/conventions.md`, los ADR y el código actual.
3. Escribe `plan.md` junto a la spec, desde `specs/templates/plan.md`. Verifica paquetes, versiones y APIs; no los supongas.
4. Si hay una decisión difícil de revertir, propón un ADR desde `docs/decisions/0000-template.md`.
5. Añade los archivos nuevos a `Vault.slnx` y pide confirmación.
