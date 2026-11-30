---
name: books-study-plan-review
description: Review books-study plans and changes for requirement fidelity, abstraction, task coverage, usable dependencies and evidence honesty. Use before accepting a migration plan or workflow revision.
---

# Reviewing plans and coverage

Adapted from xiigen-open-llm by **Luba Karpenko, Genie Soft LTD**. See [source and adaptation records](../../../docs/skill-sources.md) and the [preserved upstream license](../../../LICENSES/xiigen-open-llm.txt).

## Inspect the actual candidate

Read the request, candidate plan, applicable local skills and changed templates or prompts. Record the version and review scope. Do not accept an author's status summary in place of the files.

Check each original requirement against a concrete step, output and acceptance check. A future step is not a completed result. A reference to a missing private file is not an available dependency.

## Review meaning and completeness

Verify that chapters start from real tasks and shared purposes. For every algorithm, explanatory unit and improvement, find the task it serves. For each task requirement, follow the explanation, method, implementation or other realization, and evidence at every promised level.

Test many-to-many cases. A shared method need not become a chapter. A task requiring several methods must have an integrated solution. Check that constraints, assumptions and failure cases survive each transition.

For computational algorithms, require multiple explanation depths and at least three meaningful code levels with explicit correspondence. A minimal example must not stand in for the complete task. Code can be inapplicable to a genuinely noncomputational task, but missing tools or work do not establish inapplicability.

Review improvements against the baseline, affected requirement, comparison cases, benefits, tradeoffs and retained requirements. Higher complexity is not evidence of benefit.

## Challenge the plan with concrete cases

Simulate an ordinary task, a different subject, a missing-source case and a solution that meets one requirement while missing another. Check that the instructions expose the gap. Keep the scope bounded; do not claim exhaustive validation.

Check that all relevant source items have an explicit disposition. A heading or table-of-contents mention is insufficient source support. Links establish navigation, not semantic completeness.

## Check public usability

Required skills and supporting instructions must be local. Inspect relative links, public/private boundaries, attribution and edition handling. Ensure named books, purchase links and programming choices stay in the selected example.

Read one representative passage as a newcomer. Explain the goal, action and outcome before identifiers. Use [human communication](../books-study-human-communication/SKILL.md).

## Return actionable findings

For each finding, identify the affected passage, the requirement missed, a concrete failure example and the smallest correction. Distinguish a correctness problem, a design tradeoff and an editorial preference.

Recheck repaired sections. State what was inspected, simulated or run and what remains unknown. Never turn a marker scan, file count or historical review into proof of current correctness or learning effectiveness.

## Completeness at each promised level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.
