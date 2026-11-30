# books-study

Turn books into learning materials that help people understand and solve real problems.

Bring one or more books, a learner profile and a goal. Start with situations people encounter, identify the tasks they need to solve, and build explanations, methods, practice and implementations around those tasks. Group related tasks into chapters. Use the books as sources and check the coverage of their relevant content.

## Start here

- Read the [migration plan](docs/migration-plan.md) for the sequence of useful commits.
- Use the [input templates](templates/README.md) and [task-to-solution map](templates/task-to-solution-map.md).
- Read the [local project skills](.agents/skills/README.md) before maintaining the workflow.
- Read the [English image lesson and continuation package](examples/first-lesson/README.md).
- Use the [continuation prompt](examples/first-lesson/continue-learning-prompt.md) with your own books.

The repository currently provides the foundation, migration plan, input and coverage templates, and five local skills for architecture, planning, review, prompt design and human communication. The expanded English image lesson, four teaching diagrams, a C#/.NET training lab with preserved results and two output figures, a continuation preparation plan and a continuation prompt are also available. Full acceptance of the image topic remains open: separate named-architecture implementations and real-photo evaluation still need work. The eight specialized book-processing skills remain planned work.

## Books are replaceable inputs

The public repository contains descriptions and placeholders. Supply your own legally obtained books locally. Replacing books changes the collection records, source map and dependent learning material; it does not require rewriting the reusable skills.

Choose explanation and practice appropriate to the subject. For a computational algorithm taught as a way to solve a task, provide code at multiple declared complexity levels and verify the solution. For a noncomputational subject, use the actual reasoning, evidence or procedure and explain why code is inapplicable. Missing implementation work is a gap.

## Publication and licensing

All public material is English. Original project contributions use **AGPL-3.0-only**; see [LICENSE](LICENSE). The local management skills are adapted from [xiigen-open-llm](https://github.com/lubochka/xiigen-open-llm), by **Luba Karpenko, Genie Soft LTD**. Their upstream AGPL-3.0 license includes an additional attribution requirement, preserved in the [upstream license](LICENSES/xiigen-open-llm.txt) and [third-party notices](THIRD_PARTY_NOTICES.md).

Books are not included or relicensed. Follow the [publication policy](docs/publication-policy.md) before each public commit.

## Contributing

Work on main. Follow [AGENTS.md](AGENTS.md) and the [maintainer guide](docs/maintainer-guide.md). Explain what a change enables, why it matters and how the actual result was checked.
