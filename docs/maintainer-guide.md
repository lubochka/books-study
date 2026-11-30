# Maintaining a clear, reusable learning workflow

The author of a plan must explain what a person can accomplish, how the work proceeds and how its result can be judged. The reader should not need knowledge of the source project's history to understand the method.

## Mandatory project skills

The Studies project requires the following skills from the user-designated repository. Load them before the relevant work, read the applicable instructions and apply them to the current task.

- [Architecture and task scope](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/architect-behavior-classifier-SKILL.md): identify the requested result and choose a concrete structure that preserves it.
- [Planning work in stages](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/phase-planning-SKILL.md): give each step a purpose, usable output, dependency and meaningful check.
- [Reviewing the plan](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/plan-review-SKILL.md): examine the whole requested outcome, including omissions and misleading completion claims.
- [Preparing and correcting prompts](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/prompt-patch-authoring-SKILL.md): identify the actual failure, choose a proportionate correction and preserve correct behavior.
- [Readable explanations](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/output-readability-gate-SKILL.md): explain meaning before technical identifiers and check the text as an unfamiliar reader.
- [Explaining architecture clearly](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/human-readable-architecture-audit-SKILL.md): explain what the parts do, how they work together and what the evidence actually establishes.
- [Human communication glossary](https://github.com/lubochka/llm_mvp_core/blob/codex/dpo-implementation/docs/skills/human-communication-GLOSSARY.md): distinguish a subject, a task, a method and a measurement.

These are maintainer instructions for this project, not source books or runtime dependencies of the public learning workflow. The public skills being developed must contain the instructions their users need. Do not copy unrelated upstream product requirements into book-processing instructions.

## Review questions

Can a new reader explain the goal and the next action without looking up a hash or internal term? Does every proposed commit leave something useful? Would the step still make sense for a history, language or mathematics book? Are optional techniques presented as optional? Does the proposed check show the result that the prose claims?

A specific example can illustrate a rule. It cannot silently become the rule. Keep its identity and migration history in the example brief.

## Correction made during planning

The earlier plan mixed a universal process with the history and activities of one lesson. Its commit table asked readers to interpret source hashes, and its mandatory sequence required several techniques that other subjects would not need.

The revised plan describes the general process first, uses meaningful commit titles and gives the selected example its own brief. Additional methods are chosen for a learning purpose. The project instructions now explicitly require loading the skills above.

For this correction, the communication glossary, architecture-explanation skill and prompt-authoring skill were read directly, together with the task-applicable sections of the larger architecture, planning, plan-review and readability files. The review covered the general workflow, example boundary, optional methods and clarity. It does not claim an exhaustive audit of those large upstream files, completed lesson migration or tested learner outcomes.
