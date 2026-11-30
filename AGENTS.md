# Working on books-study

Read the current request, the [migration plan](docs/migration-plan.md), relevant files and the local skills before changing the project. Public instructions must work from a checkout of this repository.

## Load the local skills

For architecture, planning or workflow changes, read all five skills below. For a narrower task, read human communication and every skill whose description applies. Read the actual instructions; a link or remembered filename does not establish that they were loaded.

- [Architecture](.agents/skills/books-study-architecture/SKILL.md)
- [Planning](.agents/skills/books-study-planning/SKILL.md)
- [Plan review](.agents/skills/books-study-plan-review/SKILL.md)
- [Prompt design](.agents/skills/books-study-prompt-design/SKILL.md)
- [Human communication](.agents/skills/books-study-human-communication/SKILL.md), including its local glossary

For lesson authoring, also load [child learning](.agents/skills/books-study-child-learning/SKILL.md) when its description applies. For a completeness or publication review, load [lesson validation](.agents/skills/books-study-validate-lesson/SKILL.md) and its [learning-evidence notes](docs/skills/learning-evidence.md).

These are local adaptations. Their public upstream references are provenance, not required reading or runtime dependencies. Preserve their attribution and license notices. Do not add an external mandatory skill link: copy permitted material into this repository, adapt it and review the local result first.

## Organize learning around tasks

Start with an ordinary-world situation and the people affected. State a concrete task, its desired result, constraints and success criteria. Develop solution approaches and explanations at declared depths. Introduce each algorithm, concept and improvement through its role in those tasks. Group chapters by related tasks.

Use the [task-to-solution map](templates/task-to-solution-map.md). Check relevance upward and completeness downward: every method and explanatory unit must serve a named task, and every requirement above it must have actual coverage below it at each promised level. A heading or link is not coverage evidence.

For computational algorithms within scope, require multiple explanation depths and at least three meaningful code complexity levels, with an explicit correspondence between them. A small illustration may cover part of a task; also identify and verify the integrated solution covering the whole task. Preserve constraints and failure cases throughout. Do not mark missing code as optional.

Noncomputational work uses its genuine methods, evidence and procedures. Record why code is inapplicable to a particular task; do not invent algorithms or programming requirements for it.

Each improvement must identify the baseline limitation, affected task requirement, proposed change, expected benefit, tradeoffs and comparison evidence. Do not equate extra complexity with improvement.

## Introduce knowledge through meaning and action

Lesson writing, explanation review and support for younger learners must apply the [human communication skill](.agents/skills/books-study-human-communication/SKILL.md).

Introduce what a concept is, why it is useful and what a person or program does with it. Follow with a concrete example, its result and the next question. For comparisons, describe each option's properties and contribution to the task.

Build introductory formal reasoning on familiar operations relevant to the actual task and learner. For example, a quantitative lesson can connect tables and coordinates to matrices and indices, weighted sums to filters, shares to probability, and changes in error to derivatives. Other subjects use their own observations, representations and reasoning. Include the meaning of notation, intermediate steps and an action the learner can try.

Choose headings by the question and depth of explanation. Preserve precise mathematical conditions and meaningful method limits alongside the relevant operation. Review section openings for a substantive introduction rather than an anticipatory rebuttal of an unexpressed misconception.

## Check each method and explanation depth

Trace the real task, prerequisites, intermediate actions, worked example, interpretation, independent changed case and corresponding implementation evidence. Use a worked solution, then gradually reduce support. Check analogy correspondences and limits. Compare methods through enough steps to reveal their different behavior.

Distinguish source-supported claims, original teaching examples and observed run results. Preserve selective-reading limits and inherited execution provenance. Keep explanatory gaps visible alongside missing implementations.

## Keep the method independent of the example

Reusable instructions must accept different subjects, collection sizes, formats, audiences and prior knowledge. Put selected books, purchase links, fixed activities, programming-language choices and example-specific limits in the [example brief](docs/examples/first-example-brief.md).

Keep a source inventory for completeness, including relevant algorithms, concepts and improvements. Mark each as covered, deferred, unsupported or outside the agreed scope, with a reason. Do not silently delete difficult material to claim completeness.

Publish exactly one completed example in the initial migration. A small replacement walkthrough must not become a second completed lesson.

## Language and workflow

Public documents, skills, prompts, captions, alt text, exercises, code comments and commit messages are English. Preserve exact names, syntax and required legal notices. Converse with the requester in their chosen language.

Use main and preserve concurrent work. If direct writes are blocked, use the authorized pull-request fallback, merge and remove the temporary branch.

Use at most five rounds per request, five tool uses per round, three minutes per round and ten minutes overall. Commit and publish each round with changes, and show a brief meaningful progress update. A direct GitHub commit is already remote; describe it accurately.

## Inspect before publishing

Follow the [publication policy](docs/publication-policy.md). Keep books, extracts, private source links, private paths, credentials and personal records out of public files. Mandatory instructions must resolve locally. Public upstream links may identify provenance.

Review changed content and resolve relative links. Distinguish source reading, editorial review, rendering, calculation, compilation and execution. A review applies to the inspected version. Never infer learner effectiveness from editorial review.

When a user identifies a failure, answer the question directly, locate the rule that allowed it, repair that rule and verify the repair before resuming dependent work. Do not substitute a status report for an authorized correction.

## Completeness at each promised level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.
