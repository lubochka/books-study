# From books to learning materials

## What this project helps people do

A reader brings one or more books and a learning goal. The project helps an author understand what those books teach, arrange the material in a useful order, explain a selected topic, and prepare practice that shows whether the explanation makes sense.

The method must work with different subjects, book counts and audiences. A history lesson might ask the reader to compare accounts; a language lesson might ask for a short conversation; a mathematics lesson might ask for a reasoned solution. The choice follows the learning goal.

The public repository will provide reusable skills, prompts and templates. Books remain local inputs, represented publicly by descriptive placeholders. Its first release will also contain one completed lesson to show the method in use. The [first example brief](examples/first-example-brief.md) identifies that lesson and its books; those choices do not define the general method.

All material published in this repository is English. Input books may be in another language. A user of the method can choose another output language for their own work; material contributed here follows the repository's English requirement.

## How to read this plan

Each step below is one proposed commit with a useful result. First we establish the shared workspace. Then we add the skills in the order an author uses them with a book collection. Finally we prepare the selected example and check that a different collection can follow the same process.

After the reusable project has been built, someone processing new books reuses its skills and follows the source-reading, planning, writing and review steps. They do not have to rebuild the project or reproduce our example.

An additional method earns its own commit when the lesson needs it. Games, programming, diagrams, experiments and activities with physical objects are choices; they are not compulsory stages for every book.

## The commit sequence

### Commit 1 — Create a place to share the method

Establish the public repository, its English introduction, working instructions and AGPL-3.0 license. Explain which material belongs in public and which stays local. Preserve required notices whenever third-party material is included.

The result is a workspace an unfamiliar contributor can understand. Check its public visibility, main branch and actual files. Before this and every later public commit, inspect the content being published; source books, extracts, private records and credentials must stay out.

**Commit message:** `Create the public study workspace`

### Commit 2 — Describe the books and the learner's goal

Provide an intake skill and simple records for the book collection and learner. Record each book's identity and edition, the learner's prior knowledge, the desired outcome, the intended depth and the requested form of learning material. Keep the mapping to real files in a private local record.

The result tells the author what is available and whom the material should help. It accepts any positive number of books. Duplicate identifiers must be resolved; an unavailable or unreadable book must be recorded as missing. Unknown edition details remain unknown until checked. A changed book collection invalidates the affected source mappings, rather than silently reusing them.

**Commit message:** `Describe book collections and learner goals`

### Commit 3 — Find what the books teach

Add a source-reading skill. Inspect the supplied material and build a short account of its subjects, main ideas, methods, examples and prerequisites. Record where books overlap, disagree, leave gaps or require knowledge the learner does not yet have.

Choose categories that suit the subject. Claims and interpretations may matter in one collection, while procedures and worked problems matter in another. Reading a title or table of contents is not the same as checking the supporting explanation.

The result is a map of the collection with edition-aware references and an honest account of what was inspected. Check that significant material has not disappeared simply because it is inconvenient for the first lesson. Keep copied passages and extraction work local.

**Commit message:** `Map the teaching material in a book collection`

### Commit 4 — Build a useful learning route

Add a planning skill that turns the source map and learner's goal into an understandable sequence. Create the book-collection prompt at `prompts/process-bookset.md` to guide this work through intake, source reading and planning. Decide what needs to come first, which ideas belong together, and which topics should be optional or left for later. Preserve meaningful disagreements between sources.

The result explains what a learner should be able to understand or do at each stage and why that stage belongs there. Check each proposed outcome against the books or an explicitly recorded need for another source. Record the reason for deliberate omissions.

**Commit message:** `Arrange source material into a learning route`

### Commit 5 — Give one lesson a clear purpose

Add a topic-preparation skill and its authoring prompt at `prompts/process-topic.md`. Select a manageable part of the learning route and state its purpose in ordinary language: what should the learner be able to explain, compare, solve, make or perform afterwards?

Prepare the lesson brief: the starting knowledge, relevant sources, the explanation to develop, a suitable activity and a way to judge its result. An existing lesson may be revised through the same brief; starting from a blank page is not required.

The result is a concrete authoring task. Check that its scope fits one learning unit and that the chosen activity can reveal the intended understanding. Preserve the requested mode: planning, writing or revising.

**Commit message:** `Prepare a focused lesson brief`

### Commit 6 — Write an explanation the reader can follow

Adapt the clear-writing skill. Begin with a question, situation or example that makes the topic meaningful. Develop the explanation in manageable steps, introduce necessary terms, and make the connections between ideas explicit.

First write one short passage and check its meaning before expanding the whole lesson. Keep necessary explanations and worked examples together so the learner can follow the lesson without chasing references. Technical source notes remain available to the author separately.

The result is a readable draft. Check it against the actual sources and the learner's starting knowledge. A simpler explanation must preserve the important distinctions; an analogy must also explain where it stops being useful.

**Commit message:** `Write a clear and self-contained lesson`

### Commit 7 — Let the reader try and explain the idea

Add a practice-and-feedback skill. Choose work that fits the goal: a comparison, a calculation, an interpretation, a discussion, a design, a demonstration or another suitable response. Offer the amount of support the learner needs, then provide a chance to work more independently.

Include useful hints, a worked answer or clear assessment criteria. Where several answers are reasonable, explain how to judge their reasoning rather than presenting one arbitrary answer as the only correct one.

The result gives the learner a meaningful attempt and feedback. Check that the activity tests the lesson's purpose, that the instructions are complete, and that another attempt can help after a mistake.

**Commit message:** `Add practice with useful feedback`

### Commit 8 — Check the lesson and improve it

Add the review skill. Compare the draft with its brief and sources. Look for missing prerequisites, unsupported claims, misleading simplifications, confusing instructions and practice that checks the wrong thing. Read it as someone who has not seen the project before.

Check the outputs actually used. Recalculate worked answers, inspect a procedure, render and view an illustration, or run a program when one is included. Those checks depend on the lesson; a text-only subject does not need a programming environment.

The result is a corrected lesson and a concise account of what was checked. Tie the review to the actual files being reviewed. Editorial review and technical checks do not prove learning gains with real students.

**Commit message:** `Review the lesson against its purpose and sources`

### Commit 9 — Prepare the result for sharing

Extend the review skill with publication checks and provide the publication prompt at `prompts/publish-lesson.md`. Finish the bibliography, source-edition notes, permissions and asset credits. Include the intended learning material and any supporting files it genuinely needs.

The result is a coherent package ready for the requested form of sharing. Check that references resolve, the current review describes the current material, and the public contents contain only permitted material. If the input and referenced editions differ, verify the relationship instead of transferring page numbers automatically.

Purchase links may be included in an overview when requested. They must describe the actual edition and must not interrupt the learner's explanation.

**Commit message:** `Prepare a reviewed learning package for sharing`

### Commit 10 — Show the method through the first existing lesson

Apply the general method to the first lesson already developed in Studies. Use the separate example brief for its identity, source books and migration needs. Translate and adapt that lesson into English, retaining only material that has been checked for the public release.

This is the example-specific part of the migration. Add any optional supporting skills that its actual activities need. The result is exactly one completed example with original or permitted assets, source references and the requested Amazon links to English editions.

Check the translated lesson itself. Earlier reports about the original lesson do not verify the new version. Keep any remaining limitation visible.

**Commit message:** `Publish the first worked example`

### Commit 11 — Show how the process works with different books

Use a small original or openly licensed sample from a different subject and a different collection size. Walk through intake, source mapping, the learning route and a topic brief. Then trace how the same writing, practice and review instructions would handle that brief.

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
| Code, a calculation or an experiment | The subject calls for an executable or observable demonstration. | The chosen procedure is appropriate and the claimed result was actually checked. |

A text-only lesson with an explanation, discussion task and assessment criteria can be complete. Omitting an unnecessary method is a design choice, not missing work.

## Where the results belong

These paths support the process; they do not determine its subject.

| Result | Planned location |
| --- | --- |
| Reusable book records and learner profile | `templates/bookset.json`, `templates/learner-profile.json` |
| Example of private file mapping | `templates/local-sources.example.json` |
| A selected collection's public metadata | `booksets/<collection-name>/` |
| Local books and extraction work | `private/`, excluded from Git |
| Source map and learning route | `work/<collection-name>/source-map.md`, `work/<collection-name>/learning-route.md` |
| Lesson brief and draft | `work/<collection-name>/lessons/<topic-name>/` |
| Seven core skills added with steps 2–8; publication extends the review skill | `.agents/skills/books-study-intake/`, `books-study-map-coverage/`, `books-study-plan-curriculum/`, `books-study-process-topic/`, `books-study-readable-lessons/`, `books-study-practice/`, `books-study-review-publication/` |
| Optional supporting skills, added only with a concrete use | Separate named folders under `.agents/skills/` |
| Public first example | `examples/first-lesson/` |
| Selected example's source and migration choices | [First example brief](examples/first-example-brief.md) |

All core skill folders are under `.agents/skills/`. Each core skill is introduced by the corresponding numbered step. Each receives a complete SKILL.md explaining when to use it, its inputs, its actions, its outputs and how to check them. Bookset, topic and publication prompts call these skills through public relative references; they must not depend on access to the private source project.

Working folders are local by default. Selectively publish only reviewed outputs. Replacing books changes the collection records and source-dependent work. It must not require editing the reusable skill rules.

## How we will judge this migration

A new reader should understand how to supply books, choose a goal and produce a useful learning unit. The sequence must remain meaningful for a noncomputing subject and must handle unavailable sources honestly.

The public result must include the reusable instructions, their usable templates and prompts, and exactly one completed English example. That example needs source references, permitted assets and the requested purchase links. Checks must describe the actual published files and distinguish what was written, inspected or run.

The repository foundation, this plan and the basic book/learner input templates are available now. The intake skill, other reusable skills and completed lesson are added through the steps above. The [maintainer guide](maintainer-guide.md) records the required project skills and the review approach without making the learner depend on private project history.
