---
name: books-study-architecture
description: Design or revise the reusable books-study workflow, its boundaries and task-to-solution relationships. Use for architecture changes, abstraction failures or source-specific assumptions.
---

# Architecture for reusable book processing

Adapted from xiigen-open-llm by **Luba Karpenko, Genie Soft LTD**. See [source and adaptation records](../../../docs/skill-sources.md) and the [preserved upstream license](../../../LICENSES/xiigen-open-llm.txt).

## Start from the intended result

Read the current request, the migration plan and affected files. Identify the person, everyday situation, concrete task, intended result and constraints. Distinguish current behavior from proposed behavior.

Separate stable rules from replaceable inputs. Book identities, editions, subject matter, audience, programming language and selected activities are inputs or example choices. They must not become universal requirements.

## Design the relationship

Trace the situation to concrete tasks, solution approaches, explanations at declared depths, algorithms or other methods, implementations and evidence. Group chapters around related tasks.

Use the [coverage template](../../../templates/task-to-solution-map.md). Preserve many-to-many relationships. Each explanatory unit, algorithm and improvement needs a concrete task connection. Each parent's requirements need actual coverage below it at every promised level.

Computational algorithms require multiple explanation depths and at least three meaningful code levels, with explicit correspondence. Mark partial demonstrations and identify the integrated solution. For other subjects, preserve their actual reasoning or procedures and explain code applicability.

For improvements, state the baseline limitation, affected requirement, expected benefit, tradeoffs and evidence needed to compare outcomes.

## Investigate before declaring a blocker

Scan the current plan and relevant source material for the concern. Check decisions and existing instructions before inventing a new component or requirement. Classify the unresolved issue by consequence: incorrect downstream results, an architectural tradeoff, or wording. Explain the consequence and smallest useful correction.

Do not use file counts, new timestamps or larger documents as evidence of stronger architecture. Simulate what a reader would actually do and inspect.

## Keep dependencies public and local

All mandatory skills and instructions must exist in this repository. Public upstream links document provenance; they do not replace local instructions. Copy only permitted material, retain notices, remove unrelated product assumptions and test the adaptation.

## Deliver and check

Produce a readable design or change with purpose, inputs, actions, outputs, dependencies, failure cases and acceptance evidence. Review a computational task, a noncomputational task and an unavailable-source case when changing the general method. These are bounded simulations, not proof for all subjects.

When a user exposes a flaw, answer why, identify the weak governing rule, repair it and verify the repair. Continue already-authorized work. Use [planning](../books-study-planning/SKILL.md), [plan review](../books-study-plan-review/SKILL.md) and [human communication](../books-study-human-communication/SKILL.md).

## Completeness at each promised level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.
