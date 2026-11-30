# Sources and adaptation of local project skills

The local management skills are adapted from the public [xiigen-open-llm](https://github.com/lubochka/xiigen-open-llm) project, by **Luba Karpenko, Genie Soft LTD**. The upstream license is AGPL-3.0 with additional attribution terms under section 7(b). Its complete text is preserved in [LICENSES/xiigen-open-llm.txt](../LICENSES/xiigen-open-llm.txt).

The adaptations are included in this repository and are modified works, not unmodified copies. Required working instructions are local. The following links document provenance and are not prerequisites for using the skills.

## Inspected public sources

Retrieved on 2026-11-30 from branch `mainv2`. Blob identifiers identify the exact inspected contents even if the branch later changes.

| Upstream file | Observed Git blob | Local adaptation |
| --- | --- | --- |
| [architect-behavior-classifier-SKILL.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/architect-behavior-classifier-SKILL.md) | `e169fcfc7baca798689ff3325c4677004f1ed576` | Architecture |
| [phase-planning-SKILL.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/phase-planning-SKILL.md) | `27ba212c829148158511c7a5a69bc418abfc276c` | Planning |
| [plan-review-SKILL.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/plan-review-SKILL.md) | `adc75fce0a60b2d81805b44efef1cb453957c3df` | Plan review |
| [prompt-patch-authoring-SKILL.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/prompt-patch-authoring-SKILL.md) | `063fe9ca26b2a7921279dd803db91ac4e2551c2c` | Prompt design |
| [output-readability-gate-SKILL.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/output-readability-gate-SKILL.md) | `208572796888729e29479a8544cc19f697e12c74` | Human communication |
| [human-readable-architecture-audit-SKILL.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/human-readable-architecture-audit-SKILL.md) | `3e9b89f8efe1fe27d1380eb5b2489bd3ebf7228b` | Architecture and human communication |
| [human-communication-GLOSSARY.md](https://github.com/lubochka/xiigen-open-llm/blob/mainv2/docs/skills/human-communication-GLOSSARY.md) | `b79bf5beae2ed1819e66272fc052ceab0f21dff7` | Local communication glossary |

Upstream license blob: `a326a19524c7b7121129a9448f9cc72c45e1c67c`.

## What was adapted

The local versions retain the applicable ideas: inspect existing decisions before raising a concern; plan against actual requirements and dependencies; review the candidate rather than its status labels; repair prompts using concrete failure and success examples; explain human meaning before identifiers; distinguish subjects, tasks, methods and measurements; and tie claims to inspected evidence.

They translate and condense those rules for English book-processing work. They add the task-to-solution coverage contract, replaceable-book boundary, multiple explanation and code levels, and local dependency requirement. The communication adaptation preserves the upstream rule that code-style identifiers must not replace human meaning.

Rules about the upstream model-training product, named operators, model choices, internal ledgers, fixed review counts and unavailable companion files are not imported as this project's requirements. Their omission is an explicit adaptation decision. The current request and this repository's instructions determine work scope.

The source files are large. Relevant architectural, planning, review, prompt and communication sections were inspected; this record does not claim an exhaustive audit of the entire upstream library.

## Maintaining the copies

Review updates against these recorded source versions, preserve attribution and license terms, and adapt only what the project needs. Keep supporting references local. Check the resulting instructions against real project tasks and inspect for private links before publishing. Updating a provenance URL alone does not update a skill.
