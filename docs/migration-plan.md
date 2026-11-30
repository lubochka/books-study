# From real-world tasks to a coherent learning book

## The result we are building

A reader brings books and wants to understand or do something useful. We begin with situations people encounter, identify concrete tasks within them, and use the books to develop ways of solving those tasks. Related tasks become chapters. Explanations, algorithms, practice and code belong where they help the reader reach the result.

The workflow must accept different subjects, collection sizes, source formats, audiences and prior knowledge. Books remain local inputs represented publicly by metadata and placeholders. Articles, official documentation, datasets and checked observations may also support the tasks; a project may use those sources without a book. The first release contains reusable skills, templates and prompts, plus exactly one completed English lesson. The [example brief](examples/first-example-brief.md) identifies that lesson and its books.

All public material is English. Input books may use another language. A private user may choose another output language without changing the method.

## The relationship every plan must preserve

| Layer | What it must establish | What the next layer must cover |
| --- | --- | --- |
| Everyday situation | Who needs help, what happens, and why the outcome matters. | Concrete tasks that address the stated need. |
| Task | Inputs, desired result, constraints, failure cases and success criteria. | A solution approach for every requirement in scope. |
| Solution and explanation | How the task can be solved, alternatives, prerequisites and explanations at declared depths. | Methods that implement the reasoning without dropping requirements or changing meaning. |
| Algorithms and other methods | What each method does, why it fits, its assumptions and limits, explained at the declared depths. | A practical realization of every required operation and condition. |
| Code or other realization | Multiple code complexity levels for computational algorithms; appropriate worked procedures or reasoning for other subjects. | Checks of both the parts and the integrated task result. |
| Evidence and feedback | Actual examples, calculations, runs, assessments and useful feedback. | A supported decision about each promised outcome and any remaining gap. |

This is a many-to-many relationship: one task may need several methods, and a method may help with several tasks. A foundational explanation must identify the task-relevant reasoning it enables. An improvement must identify the task requirement it improves, the baseline limitation, benefit, tradeoffs and comparison evidence.

Check the relationship in both directions. Upward, every algorithm, explanatory unit and improvement must have a concrete purpose. Downward, every requirement of each parent must be covered by actual content and behavior below it at every promised level. A chapter title, link, source mention or code file alone does not establish coverage.

Explanation depth and code complexity are separate choices. Define their correspondence explicitly; do not demand an artificial combination of every level with every other level. Computational algorithms in scope need at least two meaningful explanation depths and three meaningful code levels: a transparent solution on small inputs, a working method on manageable data, and an integrated application with input preparation and useful output. Include expected results and a changed-input case. Distinguish implementing a method from calling a library; an API call does not explain the algorithm's internals. Small examples may demonstrate only part of a task. At each declared explanation depth and code level, the examples and implementations must collectively cover every applicable parent requirement, including an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponing technical detail must not remove a promised outcome, constraint or failure case.

For a noncomputational subject, identify its real reasoning, evidence or procedure and explain why code is inapplicable to that task. A missing source, explanation, tool or implementation remains a gap. It must not be relabeled inapplicable to make the plan appear complete.

Use the [task-to-solution map](../templates/task-to-solution-map.md) from planning through publication.

## Transfer a topic into a lesson through small substantive steps

For each required task and method, the lesson brief records:

- The real-world purpose, input, required output and conditions.
- The learner's known actions and the next substantive idea.
- The algorithm's intermediate actions and representations at each explanation depth.
- A bridge from a familiar action to a calculation, notation and general meaning where mathematics is needed.
- A worked example and a changed case that uses the same reasoning.
- The corresponding code levels, integrated result and evidence for each claim.
- The question or limitation that leads naturally to the next fragment.

Introduce mechanisms from the first declared depth. Establish prerequisites from the learner profile and taught material. In a computing lesson, arithmetic, tables, coordinates and proportions can open a route to vectors, matrices, probability and derivatives. The author makes the necessary intermediate steps explicit. In another subject, choose its own familiar actions and formal representations.

Start a concept with its meaning, purpose and actions. Follow with an example and a connected next question. Compare alternatives through their properties and use. Exact mathematical negation and domain conditions retain their explanatory role. Keep references in author-facing material and embed the necessary figures, calculations and worked explanations in the lesson.

The review examines both substantive coverage and the continuity of reading. Each paragraph must follow from a goal, question or result already introduced; every changed object or setting receives a clear transition. A small step adds knowledge while keeping the assigned task's outcomes and conditions visible.

## Validate the teaching relationship at each depth

Use the local [lesson-validation skill](../.agents/skills/books-study-validate-lesson/SKILL.md) and, when preparing scaffolded explanations, [child learning](../.agents/skills/books-study-child-learning/SKILL.md). Their [research notes](skills/learning-evidence.md) describe the sources and reading limits.

For each task–method–depth combination, require prerequisites, intermediate actions, a worked example, interpretation, independent application and corresponding realization with evidence. Progress from a demonstrated solution to a partly completed attempt and a changed independent case. Inspect analogy correspondences and limits. Compare methods on enough steps for their different behavior to be visible.

Keep source-supported claims, original educational examples and observed run results distinct. Assign missing explanatory steps concrete work, alongside implementation gaps. These supporting skills are available now; they do not by themselves complete the remaining processing stages.

## How the commits work

Each step adds a reusable capability and produces a reviewable result for a collection. The commit subjects below describe the planned migration sequence, not a claim that all steps are already implemented. After the workflow exists, a new collection reuses these capabilities and records its own processing stages.

The repository foundation, local management skills, input/coverage templates and first-example working files are present. The numbered sequence continues to govern the remaining book-processing skills, operating prompts and acceptance of the completed example. File presence and imported results are recorded separately from completion of those stages. Read the [maintainer guide](maintainer-guide.md) before that work.

### Commit 1 — Establish a public, self-contained workspace

Provide the English introduction, AGPL-3.0 license, publication rules and local management skills. Preserve third-party notices and keep required instructions inside the repository.

**Useful result:** a new contributor can understand the purpose and work from a public checkout.

**Check:** public visibility, main branch, local instruction links and preserved attribution. Inspect every public commit for books, extracts, private references and credentials.

**Commit message:** `Create the public study workspace`

### Commit 2 — Describe people, tasks and available books

Add `books-study-intake`. Record the learner's starting knowledge, familiar operations, everyday contexts, desired outcomes, constraints, intended depths and available sources. Use actual prerequisites to design the first steps; a school-age label does not establish an absence of mathematical knowledge. Accept different numbers and types of sources; a source set need not contain a book. Add the planned project brief, real-world task register and general source catalog alongside the existing book metadata template. Keep actual file mappings private.

**Useful result:** a collection brief names whom the material serves and which concrete results matter. Initial task choices may be refined as sources are inspected.

**Check:** distinct source identities, actual availability, edition uncertainty, accessibility needs and task success criteria. Missing or unreadable inputs remain visible.

**Commit message:** `Describe learner tasks and book collections`

### Commit 3 — Map source material to tasks and expose gaps

Add `books-study-map-coverage`. Inspect contents and supporting passages. Inventory relevant ideas, algorithms, procedures, explanations, examples and improvements. For each, identify the real tasks it supports and the source edition and location. A table of contents establishes a lead, not verified support.

Use this inventory to discover omitted tasks and prerequisites. Record overlaps, disagreements and source limitations. Mark every significant item as covered, deferred, unsupported or outside the agreed scope, with a reason. Do not silently drop difficult material.

**Useful result:** an evidence-based source map and a list of tasks the collection can and cannot yet support.

**Check:** reconcile every source chapter or equivalent unit with the inventory; distinguish inspected explanations from passing mentions. No orphan algorithm, concept or improvement may be presented as covered.

**Commit message:** `Connect source material to real tasks`

### Commit 4 — Form chapters around related tasks

Add `books-study-plan-curriculum` and `prompts/plan-learning-project.md`. Provide `prompts/process-bookset.md` as a collection entry point to the same task-first instructions, without a separate planning model. Group tasks by shared purpose, decisions and prerequisites. Introduce methods when the tasks require them. Use the source inventory to check completeness without copying its order into the course.

Declare explanation depths and expected understanding. For each method, identify the concrete mechanism introduced at the first depth and the additional representations, calculations and formal ideas developed later. For computational work, declare code complexity levels and how they correspond to the explanations. Plan where each task requirement will be explained, implemented and checked. Add the planned tabular export at `templates/task-method-level-code-map.csv` using the same meanings as the existing human-readable coverage template.

**Useful result:** a learning route with task-based chapters and a planned coverage map.

**Check:** every chapter has a practical purpose; every selected source item has a disposition; all parent requirements have planned coverage at the promised levels. Simulate the route for a learner with the stated starting knowledge.

**Commit message:** `Build chapters around related learner tasks`

### Commit 5 — Define one lesson and its complete result

Add `books-study-process-topic` and `prompts/process-topic.md`. Select a manageable task or tightly related group. State its input, desired result, constraints, failure cases, prerequisites and success criteria. Choose source-supported approaches and alternatives.

Use the coverage template to assign each explanatory unit, algorithm and improvement a role. Specify the worked examples, code levels where applicable, practice and verification. Include the known-operation-to-formal-idea bridge and the causal transition between adjacent fragments. Preserve the full assigned result while dividing difficult reasoning into smaller steps. Identify which demonstrations are partial and where the complete solution will be assembled. Preserve whether the request is to plan, write or revise.

**Useful result:** an author can produce the lesson without guessing what completeness means.

**Check:** the brief covers every required part of the task; no method appears solely because a book names it. Unresolved source or design gaps are explicit.

**Commit message:** `Prepare a lesson brief with complete task coverage`

### Commit 6 — Explain the solution at several depths

Add `books-study-readable-lessons`. Begin with the real situation and a concrete task. Explain the approach through input, intermediate actions and output from the first substantive fragment. Develop formal detail through familiar operations, small calculations and interpreted notation. Introduce each concept and algorithm through the problem it helps solve.

Write and inspect one short connected passage before expanding. Keep necessary examples, explanations and worked answers together. Explain the useful correspondence of an analogy and its domain of application. Introduce concepts through what they mean and do, following the local human-communication skill. Explain improvements through a limitation the reader has already encountered.

Keep each transition connected to a goal, question or limitation of the preceding result. Keep the object and setting stable while they explain the idea; introduce a change and its purpose. A heading, story or named term cannot replace missing knowledge.

**Useful result:** the learner can follow why each method is needed and how it contributes to the same task at each declared depth.

**Check:** compare every promised explanation with its source and parent requirement. Changing depth must not change the meaning of the task, assumptions or success criteria.

**Commit message:** `Explain task solutions at multiple depths`

### Commit 7 — Realize the solution at appropriate complexity levels

Add `books-study-implement-solutions`. For computational algorithms, create at least three meaningful code levels. Explain the connection between code and the algorithm at the corresponding depth. Include inputs, dependencies, execution instructions, expected results and limits.

A small example may expose one operation. At every declared code level, assemble a complete worked solution for that level's parent task contract, preserving all its required outcomes, constraints and failure behavior. Teaching fragments do not count as completed levels. Demonstrate each claimed improvement against its baseline on comparable cases, including tradeoffs and requirements that must remain satisfied.

For a noncomputational task, produce the appropriate worked reasoning, procedure, interpretation or other realization, with explicit code applicability and its rationale.

**Useful result:** a reader can move from explanation to a concrete solution and inspect what changes with complexity.

**Check:** run code claimed as runnable in the stated environment; verify other realizations with suitable evidence. Separate illustration, compilation, execution and success on the real task. Unrun code remains unverified.

**Commit message:** `Implement and verify solutions at declared levels`

### Commit 8 — Add practice that reveals understanding

Add `books-study-practice`. Let the learner attempt the task with suitable support, then with more independence. Include hints, worked answers or clear assessment criteria and another attempt after a mistake.

Use a worked example with reasons, a partially supported attempt and a changed independent case. Ask for self-explanation and assess whether the learner recognizes the same relationship in the changed setting. Choose activities that test the required understanding, decisions and constraints. Vary the situation so success does not depend on copying a worked example. For open-ended tasks, assess reasoning and evidence rather than requiring one arbitrary answer.

**Useful result:** the learner can apply the method and understand feedback.

**Check:** every assessed outcome traces to a task requirement and taught explanation. Practice must not quietly test only the easy part of a broader promise.

**Commit message:** `Add task-based practice and useful feedback`

### Commit 9 — Review relevance and completeness in both directions

Add `books-study-review-publication`, using the available local lesson-validation skill for its explanatory checks. Inspect every required method at each promised depth and record explained, partial, mentioned, absent or not-checked status with supporting passages. Review the actual lesson, source map, code or procedures, activities and task-to-solution map. Trace every explanation, method and improvement upward to a task. Trace every task requirement downward to actual coverage at each promised level.

Check the learner's actual prerequisites, the introductory mechanism, mathematical bridges, causal transitions, source support and the implementation of each promised method. Read the opening as a route into the subject's formal reasoning, then verify that later depths extend the same solution. Verify output types actually used: recalculate answers, inspect reasoning, execute programs, or render and view assets. Treat a changed explanation, source or implementation as invalidating the affected earlier evidence.

**Useful result:** a corrected lesson with a readable account of verified outcomes and remaining gaps.

**Check:** include a counterexample where a method solves one requirement but misses another; check a beginner's calculation and a deeper application of the same idea. Read consecutive paragraphs without their headings to inspect continuity. A link or successful small demonstration cannot pass the complete task. Editorial and technical review do not prove learning gains with real students.

**Commit message:** `Review task coverage and correct the lesson`

### Commit 10 — Prepare the reviewed package for publication

Extend the review skill and add `prompts/publish-lesson.md`. Package the lesson and required supporting files. Finish bibliography, edition notes, permitted asset credits, purchase links when requested, and evidence tied to the actual files.

Keep bibliographic and purchase information in the overview and author references. Verify the actual edition and destination. Never transfer page numbers automatically between editions or translations.

**Useful result:** a coherent package readers can use from public files.

**Check:** relative links resolve; mandatory skills are local; current evidence matches current content; no books, extracts, private links or secrets are published. Retain required licenses and attribution.

**Commit message:** `Publish a reviewed learning package`

### Commit 11 — Apply the method to the selected first lesson

Use the [separate example brief](examples/first-example-brief.md). Select the current substantive source version and translate and adapt the lesson into English, including captions, activities, answers and relevant code comments. Preserve its early mathematical entry points and connected task progression. Record the source version and distinguish inherited execution records from checks performed on the adapted files. Rebuild its task-to-solution map and fill the promised explanation and implementation levels. Carry forward trained teaching implementations and their recorded successful or unsuccessful outputs with the actual experiment conditions. Track named architectures, representative real-input tasks and comparative improvements separately; each receives its own evidence and remaining work.

**Useful result:** exactly one completed public example demonstrates the reusable process, with permitted assets and the requested Amazon destinations for English book editions.

**Check:** review the English version itself, including terminology, calculations, figures, transitions and correspondence to code. Match imported execution evidence to the implementation and data version; run the appropriate checks for changed code or execution conditions. Earlier checks of a source lesson do not verify the adaptation. Remaining data, execution or source gaps stay visible and block the affected completion claims.

**Commit message:** `Publish the first worked example`

### Commit 12 — Check reuse with a different collection

Use a small original or openly licensed sample from a different subject and collection size. Walk through intake, source mapping, task-based chapters and a lesson brief. Trace a small fragment through explanation, realization, practice and review.

Include a noncomputational task, a missing-source case and a case with an unsupported task requirement. For a quantitative example, trace a familiar operation into a formal idea at the first depth and show how a later depth develops it. Change inputs and dependent material while leaving reusable instructions intact.

**Useful result:** a short replacement walkthrough explains how another reader supplies books and follows the process.

**Check:** the method handles these cases without inherited book names, language choices, fixed activities or invented code requirements. This bounded walkthrough is not a second completed example or proof of universal coverage.

**Commit message:** `Check the workflow with another book collection`

## Optional forms of explanation and practice

Choose diagrams, games, creative projects, everyday objects, discussion or extra scaffolding when they serve a stated task. Explain their role, check their accuracy and accessibility, and record the limits of analogies. Each useful addition may receive its own commit between drafting and review.

These choices do not waive required explanations, computational implementations or coverage checks. A noncomputational lesson can use prose and discussion when they actually demonstrate all its promised outcomes.

## Where the results belong

| Result | Location |
| --- | --- |
| Available management skills | [Local skill index](../.agents/skills/README.md) |
| Available book and learner records | `templates/bookset.json`, `templates/learner-profile.json` |
| Project brief, task register and general source catalog, planned in Commit 2 | `templates/project-brief.json`, `templates/real-world-tasks.csv`, `templates/source-catalog.json` |
| Tabular coverage export, planned in Commit 4 | `templates/task-method-level-code-map.csv` |
| Task requirements and coverage | [Task-to-solution map](../templates/task-to-solution-map.md) |
| Example of private source mapping | `templates/local-sources.example.json` |
| Public metadata for a collection | `booksets/<collection-name>/` |
| Local books and extraction work | `private/`, excluded from Git |
| Local source map and learning route | `work/<collection-name>/source-map.md`, `work/<collection-name>/learning-route.md` |
| Local brief, explanations, code and evidence | `work/<collection-name>/lessons/<task-name>/` |
| Eight book-processing skills introduced by commits 2–9 | Named folders under `.agents/skills/`, each with `SKILL.md` |
| Planning, collection entry, topic and publication prompts introduced by commits 4, 5 and 10 | `prompts/plan-learning-project.md`, `prompts/process-bookset.md`, `prompts/process-topic.md`, `prompts/publish-lesson.md` |
| Single completed public example | `examples/first-lesson/` |

Each planned skill must state when to use it, its inputs, actions, outputs and checks. Prompts must call local skills through relative references. Working folders are local by default; publish only reviewed outputs.

## Completion means a usable method

A new reader can supply books, choose real tasks, form related chapters, follow explanations at the declared levels, inspect implementations or other realizations, and judge the result. Every significant source item has a disposition. Every claimed covered task has actual evidence for all its requirements.

The initial migration is complete only when the reusable book-processing skills and prompts, usable templates, one reviewed English example and the bounded replacement walkthrough are present. The plan and management skills alone do not establish that completion.
