# From real-world tasks to a coherent learning book

## What this project helps people do

A reader brings a goal rooted in ordinary life: find an item in a photograph, understand a message, plan a journey, compare accounts of an event, or calculate materials for a project. The author turns that goal into specific tasks, explains ways to solve them at increasing depths, and provides appropriate worked examples, procedures and code. Chapters bring related tasks together.

Books, articles, official documentation, datasets and checked observations support this work. A source collection is an input, not the architecture of the resulting book. If the supplied sources do not explain a necessary part of a task, record and investigate that gap instead of silently removing the task.

The method must work with different subjects, book counts and audiences. A history lesson might ask the reader to compare accounts; a language lesson might ask for a short conversation; a mathematics lesson might ask for a reasoned solution. The choice follows the learning goal.

The public repository will provide reusable skills, prompts and templates. Private source books remain local inputs, represented publicly by descriptive metadata. Its first release will also contain one completed lesson to show the method in use. The [first example brief](examples/first-example-brief.md) identifies that lesson and its books; those choices do not define the general method.

All material published in this repository is English. Input books may be in another language. A user of the method can choose another output language for their own work; material contributed here follows the repository's English requirement.

## How to read this plan

Each step below is one proposed commit with a useful result. First we establish the shared workspace. Then we add the skills in the order an author turns real-world goals into tasks, explanations and checked solutions. Finally we prepare the selected example and check that a different collection can follow the same process.

After the reusable project has been built, someone creating a new learning book reuses its skills and follows task definition, source investigation, planning, writing and review. They do not have to rebuild the project or reproduce our example.

An additional method earns its own commit when the lesson needs it. Games, programming, diagrams, experiments and activities with physical objects are choices; they are not compulsory stages for every book.

## The organizing model

The direction is **real-world need → concrete tasks → solution approaches at several explanation levels → methods and algorithms at those levels → code or another appropriate implementation → observed results and justified improvements**.

A chapter groups tasks because they share a useful outcome or workflow. The fact that two algorithms occur in the same source chapter is not enough. A source inventory remains valuable for finding omissions, but it does not become the new book's table of contents.

| Element | Required meaning | Evidence needed |
| --- | --- | --- |
| Situation and task | Who needs what result, with which inputs and constraints | A specific observable outcome and success criterion |
| Chapter | Which related tasks it promises to cover | Every required task has an explicit solution path |
| Approach and method | What happens, why it helps, when it applies and where it fails | A mechanism and a worked example that produce the promised kind of result |
| Explanation level | Prior knowledge and one substantive increase in understanding | An explanation, intermediate steps and an action the learner can attempt |
| Code level | Exactly which part of the solution is implemented | Inputs, expected output, observed behavior and explicit boundaries |
| Improvement | A specific error, cost, delay or other limitation | A hypothesis, a change and a meaningful comparison |
| Source | Which assertion or method it supports | Checked content, version or edition, and an honest coverage status |

A method may serve several tasks, and a task may have alternative methods. Shared explanations and implementations may be reused, but each application still explains its own inputs, results and limits. A prerequisite also needs a path to a task. Do not invent a real deployment for a teaching algorithm merely to make it sound practical.

### Explanation depth and code complexity

These are two related axes. Age or university-year labels are optional presentation choices, not prerequisites or proof of depth. Split a difficult transition into smaller steps.

At an introductory level, explain the task, the form of its answer and one concrete principle. Next trace an example. Then expose representations and calculations. Later explain the method's mechanism, assumptions and limitations. Finally compare alternatives and justified improvements. Each level must preserve its assigned knowledge; an everyday story or a named term does not count as an explanation.

For every algorithm included in a computing curriculum, plan at least three code levels:

1. A small transparent operation with an expected result and a changed-input example.
2. A working method on manageable data, clearly distinguishing an implementation from a call to an existing library.
3. The complete assigned task, including input preparation, useful output and checks of the promised behavior.

Add comparison, training, performance and integration levels when required. A short API call can use a complex algorithm without explaining its internals. Selecting the highest supplied score demonstrates selection, not image recognition. A missing required code example stays unfinished; it cannot be reclassified as optional to close a chapter.

A noncomputing project may use a reasoned interpretation, experiment or practical procedure instead of invented code. This is an explicit project profile. It does not waive code that the user has required for a computing project.

### Coverage in both directions

Before authoring, create a map of task, success criterion, chapter, approach, method, explanation level, required knowledge, worked example, code level, expected behavior, check and supporting source.

Check **top down** that every promised result has all necessary explanations and implementations. Check **bottom up** that every algorithm, formula, improvement, exercise and code fragment has a purpose in a concrete task. Check every required level separately. One convenient demonstration does not cover a chapter's other branches.

Distinguish planned, merely named, explained, worked through, implemented, and executed with checked results. Content coverage and execution evidence are separate: a library may run without its mechanism being explained. A parent claim is complete only when all its required child results reach the required states. Rows and links alone are not evidence.

Do not generate every possible combination of task, method and depth. Define the necessary combinations with reasons, then check all of them. Account for significant source material as an application, a prerequisite, a research gap or an explicit scope decision; do not silently discard a user requirement.

An improvement must follow **observed limitation → hypothesis → proposed change → comparison → conclusion**. “Use a bigger model for better quality” is insufficient without a named problem and a check.

### Logical continuity

Every transition must follow from a goal, a question or a limitation of the preceding result. Keep the object and setting stable while they explain the idea. When they change, introduce the change and its purpose. A heading cannot repair a missing connection.

For example, a shared photograph contains a shirt and a bag. Detection gives each item a rectangle. Cropping the shirt's rectangle still keeps table pixels around its sleeves. Replacing the background therefore requires a decision for each pixel, which motivates the mask. Coordinates and mask values explain that same workflow. An abrupt “return to the blue shirt” after discussing an unconnected bag fails this check.

## Generality beyond the first source collection

The project brief declares the subject, audience, real-world tasks, prior knowledge, depth, language, output form and any required programming stack. Source identities, counts, editions, vendors and local filenames are data. Purchase destinations belong to a selected example's bibliography, never to the general workflow.

Test portability with a different subject and source type. For a route between two addresses, progress from adding route lengths to a path-finding method and a complete solution under stated conditions. Do not pretend that this also solves visiting many addresses. For a materials estimate, progress from a proportion to units, package rounding and a checked order calculation. A noncomputing example should still have a complete explanation and assessment path.

These are proposed teaching scenarios, not claims about the content of any supplied book.

## The commit sequence

### Commit 1 — Create a place to share the method

Establish the public repository, its English introduction, working instructions and AGPL-3.0 license. Explain which material belongs in public and which stays local. Preserve required notices whenever third-party material is included.

The result is a workspace an unfamiliar contributor can understand. Check its public visibility, main branch and actual files. Before this and every later public commit, inspect the content being published; source books, extracts, private records and credentials must stay out.

**Commit message:** `Create the public study workspace`

### Commit 2 — Describe real-world tasks and the learning goal

Provide an intake skill, a project brief, a learner profile and a real-world task register. For each task record the person, situation, inputs, required result, constraints and success criterion. Record prior knowledge, explanation depth, output language and any required code levels. Then register available sources with their identity and version or edition; keep private file mappings local.

The result tells the author what is available and whom the material should help. It accepts different numbers and types of sources; a source set need not contain a book. Duplicate identifiers must be resolved; an unavailable or unreadable book must be recorded as missing. Unknown edition details remain unknown until checked. A changed book collection invalidates the affected source mappings, rather than silently reusing them.

**Commit message:** `Describe real-world tasks and learning goals`

### Commit 3 — Map tasks, methods and supporting sources

Add the coverage-mapping skill. Start from the task register, identify candidate approaches, methods, prerequisites and improvements, and inspect sources for adequate explanations and examples. Account for significant material in the original scope. Record overlaps, disagreements, gaps and the work needed to obtain missing support.

Choose categories that suit the subject. Claims and interpretations may matter in one collection, while procedures and worked problems matter in another. Reading a title or table of contents is not the same as checking the supporting explanation.

The result is a task-to-method coverage map, a source catalog with version-aware references and an honest account of what was inspected. Check that significant material has not disappeared simply because it is inconvenient for the first lesson. Keep copied passages and extraction work local.

**Commit message:** `Map task solutions and source coverage`

### Commit 4 — Build a useful learning route

Add a planning skill that groups related real-world tasks into chapters and orders their prerequisites. Create `prompts/plan-learning-project.md` for task intake, source investigation and curriculum planning. Preserve `prompts/process-bookset.md` only as a compatibility entry point to this task-first process if existing consumers need it. Assign every included method its explanation and code levels, worked examples and acceptance checks. Preserve meaningful disagreements between sources.

The result explains what a learner should be able to understand or do at each stage and why that stage belongs there. Check all required connections in both directions, including every promised branch of each chapter. Check each proposed outcome against the books or an explicitly recorded need for another source. Record the reason for deliberate omissions.

**Commit message:** `Build chapters and learning levels around tasks`

### Commit 5 — Give one lesson a clear purpose

Add a topic-preparation skill and its authoring prompt at `prompts/process-topic.md`. Select a manageable part of the learning route and state its purpose in ordinary language: what should the learner be able to explain, compare, solve, make or perform afterwards?

Prepare the lesson brief: the concrete task and success criterion, starting knowledge, solution approaches, required concepts and mechanisms at every level, relevant sources, worked examples, required code levels, suitable activities and checks of their results. An existing lesson may be revised through the same brief; starting from a blank page is not required.

The result is a concrete authoring task. Check that its scope fits one learning unit and that the chosen activity can reveal the intended understanding. Preserve the requested mode: planning, writing or revising.

**Commit message:** `Prepare a focused lesson brief`

### Commit 6 — Write an explanation the reader can follow

Adapt the clear-writing skill. Begin with a question, situation or example that makes the topic meaningful. Develop the explanation in manageable steps, introduce necessary terms, and make the connections between ideas explicit. Check that each transition follows a goal or limitation of the preceding result; introduce every changed object or setting. A story does not replace knowledge, and added calculations must remain connected to the task.

First write one short passage and check its meaning before expanding the whole lesson. Keep necessary explanations and worked examples together so the learner can follow the lesson without chasing references. Technical source notes remain available to the author separately.

The result is a readable draft. Check it against the actual sources and the learner's starting knowledge. A simpler explanation must preserve the important distinctions; an analogy must also explain where it stops being useful.

**Commit message:** `Write a clear and self-contained lesson`

### Commit 7 — Let the reader try and explain the idea

Add a practice-and-feedback skill. Choose work that fits the goal: a comparison, a calculation, an interpretation, a discussion, a design, a demonstration or another suitable response. Offer the amount of support the learner needs, then provide a chance to work more independently.

Include useful hints, a worked answer or clear assessment criteria. Where several answers are reasonable, explain how to judge their reasoning rather than presenting one arbitrary answer as the only correct one.

The result gives the learner a meaningful attempt and feedback. Check that the activity tests the lesson's purpose, that the instructions are complete, and that another attempt can help after a mistake.

**Commit message:** `Add practice with useful feedback`

### Commit 8 — Check the lesson and improve it

Add the review skill. Compare the draft with its brief and sources. Check the full task-to-explanation-to-method-to-code chain in both directions and at every required level. Look for missing prerequisites, unsupported claims, misleading simplifications, broken transitions, confusing instructions and practice that checks the wrong thing. Read it as someone who has not seen the project before.

Reject an orphan algorithm, an improvement without a named limitation, an unexplained method, a code stub standing in for a result, or one example standing in for an entire chapter. Check the outputs actually used. Recalculate worked answers, inspect a procedure, render and view an illustration, or run a program when one is included. Those checks depend on the lesson; a text-only subject does not need a programming environment.

The result is a corrected lesson and a concise account of what was checked. Tie the review to the actual files being reviewed. Editorial review and technical checks do not prove learning gains with real students.

**Commit message:** `Review the lesson against its purpose and sources`

### Commit 9 — Prepare the result for sharing

Extend the review skill with publication checks and provide the publication prompt at `prompts/publish-lesson.md`. Finish the bibliography, source-edition notes, permissions and asset credits. Include the intended learning material and any supporting files it genuinely needs.

The result is a coherent package ready for the requested form of sharing. Check that references resolve, the current review describes the current material, and the public contents contain only permitted material. If the input and referenced editions differ, verify the relationship instead of transferring page numbers automatically.

Purchase links may be included in an overview when requested. They must describe the actual edition and must not interrupt the learner's explanation.

**Commit message:** `Prepare a reviewed learning package for sharing`

### Commit 10 — Show the method through the first existing lesson

Apply the general method to the first lesson already developed in Studies. Use the separate example brief for its identity, source books and migration needs. Use the latest substantive lesson and continuity corrections, not a stale snapshot. Preserve the wider curriculum map as planned work: image tasks, distinct text tasks, representations and restoration, sequential decisions, forecasts and classification, with later speech, music, temporal-data and project options. Map data preparation, training mechanisms, evaluation and improvements into the tasks that need them. Do not present this map as completed chapters. Translate and adapt that lesson into English, retaining only material that has been checked for the public release.

This is the example-specific part of the migration. Add any optional supporting skills that its actual activities need. The result is exactly one completed example with original or permitted assets, source references and the requested Amazon links to English editions.

Check the translated lesson itself. Earlier reports about the original lesson do not verify the new version. Keep any remaining limitation visible.

**Commit message:** `Publish the first worked example`

### Commit 11 — Show how the process works with different books

Use a small original or openly licensed sample from a different subject and a different collection size. Walk through real-world task definition, solution and source mapping, explanation and code levels where applicable, the chapter route and a topic brief. Then trace how the same writing, practice and review instructions would handle that brief.

Check both a normal case and a missing-source case. A collection that needs no games or programming must still have a complete path to an appropriate lesson. The author should change the inputs and source-dependent content while leaving the reusable instructions intact.

The result is a short replacement walkthrough. It can include a small draft fragment to expose a weakness in an instruction, but it must not become a second completed example lesson. This is a bounded check of portability, not evidence that every possible book has been processed.

**Commit message:** `Demonstrate the workflow with a different book collection`

## Additional methods when a lesson needs them

An author selects these methods after understanding the learning goal. Each selected addition gets a descriptive commit between drafting and final review, with its own check.

| Method | When it helps | What the author must check |
| --- | --- | --- |
| A diagram or another visual explanation | A relationship, change, structure or spatial idea is easier to see. | The image is accurate, readable and explained in the lesson. |
| Extra support for younger or less experienced learners | The learner needs smaller steps, a worked example or reduced assistance over time. | The support matches prior knowledge and still leaves room for an independent attempt. |
| A game or simulation | Meaningful decisions and their consequences help explain the idea. | The choices exercise understanding; feedback explains the consequences and permits another attempt. |
| A creative project | Making and improving something helps the learner apply the topic. | The task has a realistic scope and a useful way to inspect the result. |
| An activity with everyday objects | Acting out a relationship makes an abstract idea more understandable. | Materials and instructions are accessible, and the limits of the analogy are clear. |
| Code, a calculation or an experiment | The subject or user requires an executable or observable demonstration. Required code is planned for every included algorithm in a computing curriculum. | Every assigned level performs its promised action; distinguish arithmetic, library use, complete task execution and training. |

A text-only lesson with an explanation, discussion task and assessment criteria can be complete. Omitting an unnecessary method is a design choice, not missing work. It cannot waive an explicitly required algorithm, explanation or code level.

## Where the results belong

These paths support the process; they do not determine its subject.

| Result | Planned location |
| --- | --- |
| Project brief, task register and learner profile | `templates/project-brief.json`, `templates/real-world-tasks.csv`, `templates/learner-profile.json` |
| Task, method, explanation and code coverage | `templates/task-method-level-code-map.csv` |
| General source catalog and optional book metadata | `templates/source-catalog.json`, `templates/bookset.json` |
| Example of private file mapping | `templates/local-sources.example.json` |
| A selected collection's public metadata | `booksets/<collection-name>/` |
| Local books and extraction work | `private/`, excluded from Git |
| Task coverage, source evidence and chapter route | `work/<project-name>/task-method-level-code-map.csv`, `work/<project-name>/source-map.md`, `work/<project-name>/learning-route.md` |
| Lesson brief and draft | `work/<collection-name>/lessons/<topic-name>/` |
| Seven core skills added with steps 2–8; publication extends the review skill | `.agents/skills/books-study-intake/`, `books-study-map-coverage/`, `books-study-plan-curriculum/`, `books-study-process-topic/`, `books-study-readable-lessons/`, `books-study-practice/`, `books-study-review-publication/` |
| Optional supporting skills, added only with a concrete use | Separate named folders under `.agents/skills/` |
| Public first example | `examples/first-lesson/` |
| Selected example's source and migration choices | [First example brief](examples/first-example-brief.md) |

All core skill folders are under `.agents/skills/`. Each core skill is introduced by the corresponding numbered step. Each receives a complete SKILL.md explaining when to use it, its inputs, its actions, its outputs and how to check them. Bookset, topic and publication prompts call these skills through public relative references; they must not depend on access to the private source project.

Working folders are local by default. Selectively publish only reviewed outputs. Replacing books changes the collection records and source-dependent work. It must not require editing the reusable skill rules.

## How we will judge this migration

A new reader should understand how to define a real-world goal, decompose its tasks, obtain sufficient sources and produce a useful learning unit. Replacing sources must not change the workflow's organizing principle. Every chapter promise must have substantive explanations and required implementations; every method must have a purpose. The sequence must remain meaningful for a noncomputing subject and must handle unavailable sources honestly.

The public result must include the reusable instructions, their usable templates and prompts, and exactly one completed English example. That example needs source references, permitted assets and the requested purchase links. Checks must describe the actual published files and distinguish what was written, inspected or run.

The repository foundation, this plan and the basic book/learner input templates are available now. The intake skill, other reusable skills and completed lesson are added through the steps above. The [maintainer guide](maintainer-guide.md) records the required project skills and the review approach without making the learner depend on private project history.
