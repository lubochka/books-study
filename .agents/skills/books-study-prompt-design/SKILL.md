---
name: books-study-prompt-design
description: Create or repair prompts that guide books-study intake, planning, authoring or review. Use for ambiguous instructions, repeated output failures or missing acceptance criteria.
---

# Designing and repairing prompts

Adapted from xiigen-open-llm by **Luba Karpenko, Genie Soft LTD**. See [source and adaptation records](../../../docs/skill-sources.md) and the [preserved upstream license](../../../LICENSES/xiigen-open-llm.txt).

## Define an executable instruction

Read the task, relevant local skills, current prompt and an actual failure example when available. Identify the intended reader or agent, inputs, permitted scope, expected behavior, outputs and evidence needed to accept them.

A prompt must tell the worker what result matters, what happens first, how to handle gaps and what concrete output to return. Reference required skills locally. Keep subject-specific details in supplied inputs.

## Preserve the learning direction

Require everyday context, concrete tasks, solution approaches, explanation depths, algorithms or other methods, implementation levels and evidence. Use the [coverage template](../../../templates/task-to-solution-map.md).

For computational work, explicitly request multiple explanation depths and code complexity levels. Require the full task's constraints and failure cases to survive. Distinguish partial illustrations from the complete solution. For noncomputational work, require appropriate reasoning or procedures and an applicability explanation.

## Repair the actual failure

Identify one observed failure mode at a time. Name a check in ordinary language and include a concrete failing output and a corrected output. Choose a local patch for a local omission; restructure the prompt if its overall framing is wrong.

Example check: **Every method serves a task.**

Failing instruction: “List the algorithms in the books and make one chapter per algorithm.”

Corrected instruction: “Identify tasks people need to solve. Group related tasks into chapters. Explain each selected algorithm where it helps solve those tasks, and record any source material left outside the agreed scope.”

Compare the repair with existing instructions. Avoid introducing conflicts or forcing one arbitrary solution when several meet the requirements.

## Verify and record the result

Try the repaired instruction against the original failure and a meaningfully different case. Check an unavailable source or partial-coverage case when relevant. Inspect the generated result if generation was performed; otherwise call the check a simulation.

Record the prompt version, failure, change, check and remaining limits. Do not invent scores, model comparisons or execution evidence. An improved prompt is not itself a completed lesson.

## Completeness at each promised level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.
