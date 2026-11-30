# Working on books-study

The project publishes a reusable way to turn different book collections into learning materials. Read the current user request, the general migration plan and the relevant current files before changing them.

## Required project skills

Before architecture, planning, plan review, prompt preparation or human-facing explanation, load the mandatory skills named in the [maintainer guide](docs/maintainer-guide.md). They come from the user-designated llm_mvp_core skill directory. Read the actual applicable instructions; a link, a remembered summary or a filename is not evidence that a skill was read. Record any scope or access limitation honestly.

Apply the user's current language, scope and time constraints. Requirements specific to the upstream model-training product do not become book-processing requirements.

## Explain the work in human terms

Begin with the person's goal, then describe what happens and what result they can inspect. Someone unfamiliar with the project must understand the plan without knowing file names, internal codes or commit hashes.

Keep exact paths and identifiers in supporting references. They must not replace explanations. In commit subjects and progress messages, name the action and purpose before any identifier.

After a readability complaint, check one short corrected passage for meaning before expanding the rewrite. Review whether the change makes the document understandable; a marker scan alone cannot establish that.

## Keep the method independent of the example

General skills and the main plan must work for different subjects, collection sizes, source formats, audiences and prior knowledge. Put selected book titles, source history, fixed activities, programming choices and example-specific limitations in the example brief.

Use the public user's books and goal as inputs. Missing or unreadable sources, unknown editions and unsupported claims must remain explicit. Changing sources invalidates the affected evidence.

Diagrams, games, code, physical activities and child-oriented support are optional methods chosen for a learning purpose. A text-only lesson can be complete. Do not impose a technical subject's categories on other subjects.

The initial migration publishes exactly one completed example, identified in docs/examples/first-example-brief.md. A replacement walkthrough may check a small fragment but must not become a second completed example.

## Language and workflow

All public documentation, skills, prompts, captions, alt text, exercises, code comments and new commit messages are English. Preserve accurate names, exact syntax and required notices.

Use main. Read the current target state and preserve concurrent work. If direct writes are actually blocked, use the authorized pull-request fallback, merge it and delete the temporary branch afterwards.

Use at most five rounds per request, five tool invocations per round, three minutes per round and ten minutes overall. Save each round that changes files as a remote commit and show a concise intermediate result. A direct GitHub write is a remote commit; do not claim a local push occurred.

## Content and verification

Keep necessary explanations, examples, hints and worked answers together. Keep bibliographic details and requested purchase links in the author references and example overview.

Before every public commit inspect the content under docs/publication-policy.md. Preserve source permissions and notices. Keep books, extracts, private history, secrets and personal records out.

Review the actual changed files. Distinguish reading, source checking, rendering, visual inspection, calculation, compilation and execution. Do not claim learner outcomes from editorial review. Do not treat a previous review as evidence for a new version.
