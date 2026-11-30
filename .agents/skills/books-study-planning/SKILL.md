---
name: books-study-planning
description: Plan books-study migration or book processing as useful commits with task coverage, explicit dependencies and acceptance evidence. Use when creating or revising an execution plan.
---

# Planning useful commits

Adapted from xiigen-open-llm by **Luba Karpenko, Genie Soft LTD**. See [source and adaptation records](../../../docs/skill-sources.md) and the [preserved upstream license](../../../LICENSES/xiigen-open-llm.txt).

## Establish the request

Read the request, current plan, local architecture skill and relevant files. Preserve the requested repository, branch, scope, language, publication boundary and work limits. Distinguish planning from implementation; do not report planned files as delivered.

Inventory requirements before sequencing work. Include everyday tasks, source coverage, explanation depths, algorithms, improvements, code levels where applicable, practice, review and publication. Record missing inputs honestly.

## Build the sequence

Each commit must leave a useful, reviewable result. State its purpose, inputs, actions, outputs, dependencies and acceptance evidence. Assign every promised skill, template and prompt to a specific step. Put prerequisites before dependent work.

Start with people and tasks. Group chapters by related tasks. Keep the source inventory as a completeness check. Use the [coverage template](../../../templates/task-to-solution-map.md) to plan all parent requirements at each promised level.

For computational algorithms, plan multiple explanation depths and at least three code levels, including an integrated solution. For a noncomputational task, plan its appropriate realization and record why code is inapplicable. Do not hide missing implementation under optional activities.

## Resolve design before claiming readiness

Simulate the steps as if implemented. Check normal inputs, unavailable sources, partial solutions, changed books and the expected public result. A future execution check may remain scheduled; an unresolved design choice or missing source must remain a visible dependency.

Separate the reusable method from example details. A contributor replacing books must be able to keep the same instructions. Plan exactly the authorized number of completed examples.

## Execute bounded work

Apply the current user's tool and time limits. For this repository, use at most five rounds of five tool uses, no more than three minutes per round or ten minutes overall. Publish each changed round to main and report the useful result. Preserve concurrent work.

When a dependency blocks one step, perform other already-authorized useful work where possible. Request input only for a real unresolved choice; explain its concrete consequence.

## Finish the plan

Check every requirement against a step and every step against its dependency and result. Have [plan review](../books-study-plan-review/SKILL.md) inspect the actual plan. Report remaining gaps plainly. Planning review establishes a bounded design assessment, not implementation or learner outcomes.

## Completeness at each promised level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.
