# Maintaining the reusable workflow

A contributor should be able to understand and maintain this project from a public checkout. Required instructions live here. No private repository, account or unpublished history is needed.

## Read the local skills

| Work | Required local instructions | What they help establish |
| --- | --- | --- |
| Architecture and abstraction | [Architecture](../.agents/skills/books-study-architecture/SKILL.md) | The stable method, replaceable inputs, boundaries and task-to-result coverage. |
| Commit planning | [Planning](../.agents/skills/books-study-planning/SKILL.md) | A sequence of useful results with inputs, dependencies and acceptance evidence. |
| Independent plan review | [Plan review](../.agents/skills/books-study-plan-review/SKILL.md) | Whether the proposed steps actually satisfy the request. |
| Authoring or repairing prompts | [Prompt design](../.agents/skills/books-study-prompt-design/SKILL.md) | Clear inputs, behavior, outputs, examples and checks. |
| Every human-facing explanation | [Human communication](../.agents/skills/books-study-human-communication/SKILL.md) and [glossary](../.agents/skills/books-study-human-communication/references/terms.md) | A readable account of the goal, action, result and evidence limits. |

Load all five for a workflow or migration-plan change. These management skills are available now; the book-processing skills listed in the migration plan are separate planned deliverables.

The adaptations come from the public xiigen-open-llm library. [Source records](skill-sources.md) document the inspected upstream files, preserved terms and adaptation choices. Upstream links serve attribution and maintenance; all required working instructions are local.

## Preserve the direction of explanation

Begin with a person in an everyday situation. Define the task and the result that would help them. Develop alternative ways to solve it, then explain the relevant methods and algorithms at appropriate depths. Connect implementations and practice to the same task.

Use the [coverage template](../templates/task-to-solution-map.md) while planning, writing and reviewing. Trace each parent requirement through explanations, methods and the complete solution. Also trace every algorithm, explanatory unit and improvement back to at least one concrete task. Chapters bring related tasks together.

Computational algorithms require multiple explanation depths and multiple code complexity levels. Distinguish a deliberately partial illustration from the integrated solution. A noncomputational task needs an explicit applicability decision and its own appropriate way to demonstrate the result.

## Review the changed result

First read one representative passage for meaning. Then inspect the changed documents and simulate the workflow with a different subject. Include a missing-source case and a case where an example satisfies only part of a task.

Check source support, constraints, explanation levels, implementations, practice and evidence. Links and file counts establish navigation or presence, not correctness. Record the inspected version and any remaining gap. Previous reviews do not validate new content.

## Keep public dependencies usable

Before publication, inspect all changed text and relative links. Required skills, glossaries and instructions must be included locally. Remove private URLs and credentials. Keep book titles and purchase links in the chosen example's references rather than the reusable method.

When adapting another skill, check the actual license, retain required notices, identify the upstream version, remove unrelated product-specific assumptions, and test the resulting instructions on this project's task. Replacing a private URL with a public URL alone does not make the workflow self-contained.

## Completeness at each promised level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.
