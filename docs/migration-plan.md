# books-study: public migration plan

Date: 2026-11-30  
Target: `https://github.com/lubochka/books-study`, public, default and working branch `main`  
Source: `lubochka/cs_studies`, snapshot `a16223ebc92c630e42ae99fafe1689460072a331`  
Status: the public repository has been created by the owner and this English plan has been transferred to main. The detailed skill and lesson migration below remains planned.

## 1. Outcome and scope

Build an English-language, AGPL-3.0 project that publishes reusable skills for turning a user-supplied set of books into understandable learning materials. A user supplies legally obtained books locally, describes the learners and intended outcome, and follows a sequence of reviewable commits. The public repository contains replaceable metadata placeholders, reusable skills, prompts and templates, plus exactly one completed example lesson.

The example is the first Studies lesson, **Images: recognition and generation**, adapted from `subjects/deep-learning-and-quantum-algorithms/lessons/01-images`. Publish its English explanation, original illustrations, optional exercises and relevant code. Do not migrate subsequent lessons, the private repository history, personal study records, uploaded books, extracted book text, scans or book illustrations.

This request authorizes preparing this plan and creating the destination repository. Writing this plan does not mean that the complete lesson translation, skill migration, code execution or publication review has happened. The detailed implementation sequence below is the next body of work.

The explicit English requirement for this public project takes precedence over the general Russian-plan rule in the source project. Public prose, skill instructions, prompts, diagrams, alt text, exercises, code comments and new commit messages will be English. Upstream names and exact code identifiers remain accurate.

## 2. Decisions that make the workflow reusable

1. Start a new public history. Select and adapt individual files; do not fork or mirror the private repository or push its objects to the destination.
2. Use AGPL-3.0-only as the initial precise license identifier for original project contributions. Include the unmodified GNU AGPL version 3 text in `LICENSE`. Keep imported MIT materials under their existing MIT notices. Do not claim that the repository license licenses the referenced books.
3. Treat a book set as data. Skills use book IDs and declared inputs, never fixed authors, PDF filenames, page offsets, machine paths or an assumption of four books.
4. Keep public bibliographic metadata separate from private source locations and extraction work. Changing the book set changes configuration and evidence, not the reusable skill instructions.
5. Keep the learner's explanation self-contained. Put purchase links and detailed references in the example's README and author-facing SOURCES.md. Necessary explanation, diagrams, hints and worked answers stay in LESSON.md.
6. Depth, audience, prior knowledge, output language and optional programming language are inputs. The original eight depth labels, four illustrations, three game episodes and two workshops describe one example, not mandatory counts for every lesson.
7. Preserve honest evidence. A file being present does not prove that it was rendered, compiled, run, used by learners or verified against every source page.

## 3. Source baseline and what it teaches us

The current catalog lists six original Studies skills:

| Source skill | Public skill name | Migration step |
| --- | --- | --- |
| `studies-process-topic` | `books-study-process-topic` | Commit 05 |
| `studies-readable-lessons` | `books-study-readable-lessons` | Commit 06 |
| `studies-child-learning` | `books-study-child-learning` | Commit 08 |
| `studies-learning-games` | `books-study-learning-games` | Commit 09 |
| `studies-creative-projects` | `books-study-creative-projects` | Commit 10 |
| `studies-unplugged-learning` | `books-study-unplugged-learning` | Commit 10 |

Four upstream Scibly skills are already recorded in Studies: content-editing, didactic-reduction, scenario-generation and storyboard. Preserve their MIT license and origin if copied. They are supporting references; the public project must work without access to a private repository or an uninstalled external skill.

Relevant source history:

| Source commit | Reusable lesson for this migration |
| --- | --- |
| `23124e4a06caf5680e83b0455cb3e3ae4f0f9046` | Start with a recognizable situation and a connected explanation. |
| `3da9b14cd2f47a5b58b057529415ad27f13fd163` | Check that simplifications preserve the meaning of labels, convolution and loss. |
| `00429d514d842b8be63a7d52a9777877244e7cd8` | Keep references outside the learner's narrative. |
| `7bf9fee4869396d809642e81a830a9def1330aed` | Embed necessary code explanations and worked answers in the lesson. |
| `71deaa8f19cf57dd381b00142a2f929cf4601d05`, `08fb37db8e9ae3438489467d91f22028a1156eb7` | Make support, choices and another attempt part of learning activities. |
| `f94cb99358c638862fea0ddb9fabc894b573096b` | Give game decisions consequences and an explanation. |
| `dc7a67ebe088c370c2a662972d982dbb24ac5fb3` | Coordinate topic processing and require evidence for the actual lesson version. |
| `5769b07fcddb21514023d83990e333cd111e5901`, `4b3b9564e521f0d20ad96a708e3ce1c7726ec3e9` | Include creative work and activities with simple physical materials. |
| `d211227445caabdfeea24dfc7ae48ef86412da36`, `a16223ebc92c630e42ae99fafe1689460072a331` | Preserve the latest pixel-card and paper-card workshops and state the limits of their verification. |

These are source-history references, not commits already made in books-study. Earlier entries were recovered from the source project's first-topic reference; the latest history and current README, SOURCES and EXECUTION were read directly. Re-read actual files at the pinned snapshot before copying them.

Current limitations to carry into the migration: the old EXECUTION and REVIEW documents describe earlier material; compilation and execution of the C# demonstrations, real model inference and training are not established by those reports. A real labeled photo set and a real generator output were still recorded as incomplete. The latest README reports four illustrations, three game episodes, two workshops and two embedded C# examples. A new English review must check the actual translated files instead of inheriting old completion claims.

## 4. Public layout

The following paths are planned outputs, not claims that they already exist.

```text
README.md
AGENTS.md
LICENSE
THIRD_PARTY_NOTICES.md
.gitignore
docs/
  migration-plan.md
  workflow.md
  skills.md
  publication-policy.md
  evidence/
.agents/skills/
  books-study-intake/
  books-study-map-coverage/
  books-study-plan-curriculum/
  books-study-process-topic/
  books-study-readable-lessons/
  books-study-illustrate/
  books-study-child-learning/
  books-study-learning-games/
  books-study-creative-projects/
  books-study-unplugged-learning/
  books-study-code-examples/
  books-study-review-publication/
references/upstream/scibly/
templates/
  bookset.json
  local-sources.example.json
  learner-profile.json
  coverage-map.csv
  curriculum.md
  topic-plan.md
  lesson.md
  sources.md
  review.md
prompts/
  process-bookset.md
  process-topic.md
booksets/
  example-ml/
    bookset.json
    BOOKS.md
  replacement-demo/
    bookset.json
    README.md
examples/
  01-images/
    README.md
    LESSON.md
    SOURCES.md
    REVIEW.md
    assets/
    code/
private/                         # local only; ignored
```

The twelve public skills have a creating commit in the sequence below. Six are adaptations of existing Studies skills; six are new small workflow wrappers: intake, coverage mapping, curriculum planning, illustration, code examples and publication review. Their existence is planned, not currently verified.

Do not add a second complete lesson under the replacement demonstration. Its purpose is to demonstrate that configuration and mapping accept a different corpus.

### Book placeholders

Use metadata records, not fake empty PDFs. Each public record carries `book_id`, title, authors, language, edition, ISBN where known, publisher URL, optional purchase URL, available format, source status and redistribution status. A blank template may use null for unknown values.

Private local mappings resolve the ID to an actual file, such as `private/books/book-a.pdf`. PDFs, EPUBs, scans, OCR, extracted passages and local absolute paths never enter a public commit. Missing files produce an explicit request to supply a local source, not fabricated chapter summaries.

Record printed-page numbers and PDF-page indexes separately, tied to a specific edition. Russian-edition page references must never be presented as English-edition page references. Until an English page match has been checked, use verified chapter/section labels or mark the English locator unverified.

## 5. Commit-by-commit migration and processing staircase

Each commit must have one useful outcome, its inputs, changed files and a check. Keep this order in the first migration. A future book set reuses the installed infrastructure and repeats the content-producing steps in its own working area. Intermediate example material must be labeled draft until Commit 13 accepts it.

### Commit 01 — Create a licensed workspace for a book set

**Commit message:** `chore: initialize the public AGPL-3.0 study workspace`

**Inputs:** this plan and the explicit public-repository instruction.

**Work:** create `lubochka/books-study` as a public repository with `main`; add README, English AGENTS, LICENSE, THIRD_PARTY_NOTICES, publication policy and ignores. Copy this plan into `docs/migration-plan.md`. Exclude `private/`, local source mappings, OCR caches, books and credentials. Keep the original license text intact. Establish a mandatory file-and-content review before every public commit: only original or redistribution-authorized material may be published, with required notices included immediately. Ignore rules alone are not a publication check.

**Result:** a clean workspace that explains what a user supplies and what the project produces.

**Check:** repository visibility is Public; default branch is main; no private history is present; the initial tracked-file inventory contains only intended English project files and required license notices. A public repository must not be claimed created merely because an API call was attempted.

### Commit 02 — Register the books and replaceable inputs

**Commit message:** `feat: register replaceable book sets and source metadata`

**Inputs:** locally supplied books, bibliographic records and learner needs.

**Work:** create `books-study-intake`, the bookset and learner-profile templates, local-source mapping example, and the sample ML book inventory. Record English edition purchase destinations in BOOKS.md. Document replacement, addition and removal of books. Keep the quantum book separately identified as background inventory, not an image-lesson source.

**Result:** a reproducible input contract for any number of books.

**Check:** a missing file, unknown edition, duplicate book ID and an additional book have defined behavior; no skill assumes a personal path or a fixed title; no book content is committed.

### Commit 03 — Inspect the books and map complete topic coverage

**Commit message:** `feat: map book topics algorithms and source coverage`

**Inputs:** registered books with verified local access.

**Work:** create `books-study-map-coverage` and the coverage template. Inspect contents and relevant sections locally. Build a short paraphrased inventory of concepts, algorithms, tasks, prerequisites and examples. Record which book explains each item and whether it is a project, detailed treatment, overview, passing mention or absent. Maintain private extraction separately.

**Result:** a source-grounded map that exposes omissions and overlaps before planning lessons.

**Check:** every inspected chapter is accounted for without publishing a copied table of contents or extensive extracts; gaps and uninspected sections are visible. Do not equate a model family, learning method, evaluation metric and implementation tool. The map covers the chosen corpus, not only topics convenient for the first example.

### Commit 04 — Turn coverage into a learning route

**Commit message:** `feat: derive learning routes from source coverage`

**Inputs:** coverage map and learner profile.

**Work:** create `books-study-plan-curriculum`, curriculum template and `prompts/process-bookset.md`. Order prerequisites, practical outcomes and optional depth. Track the intended breadth of the whole book set while selecting only the first topic for publication as a completed example.

**Result:** an English learning route explaining what the learner will be able to do, why each topic comes next and what evidence is available.

**Check:** each planned outcome maps to a source or an explicit research gap; no substantial algorithm/topic vanishes without a recorded reason; deeper levels introduce manageable steps. Producing a curriculum does not silently authorize generating every lesson.

### Commit 05 — Define the first topic's processing contract

**Commit message:** `feat: adapt the topic processing skill and task prompt`

**Inputs:** selected topic, curriculum, relevant book sections and the Studies process-topic skill.

**Work:** adapt `books-study-process-topic`; create topic-plan and sources templates and `prompts/process-topic.md`. Specify learning outcomes, prerequisites, scenario, source map, expected artifacts, optional code and acceptance criteria. Support planning, authoring and revision as distinct requested modes.

**Result:** an executable authoring brief for one topic.

**Check:** every requested outcome has a concrete expected explanation or activity and a check. A prompt includes one understandable successful example and a failure example. A review request does not become an instruction to produce unrelated lessons.

### Commit 06 — Write the first understandable explanation

**Commit message:** `feat: adapt readable lessons and draft the image lesson`

**Inputs:** the topic brief, readable-lessons skill and the current first lesson.

**Work:** adapt `books-study-readable-lessons`; verify redistribution permission and preserve the appropriately attributed Scibly content-editing, didactic-reduction and scenario-generation references together with their MIT notice before the first public import. Translate and adapt one representative English explanation, check it, then build the connected lesson. Retain the recognizable store-photograph scenario where it still helps.

**Result:** a self-contained draft LESSON.md with gradual explanations.

**Check:** a reader understands the problem, action and result without opening another file; terms follow an understandable example; prerequisites and analogy limits are explicit; translation preserves technical meaning. No translated book passage is presented as original lesson prose.

### Commit 07 — Add original illustrations that explain the ideas

**Commit message:** `feat: add original diagrams for the first example lesson`

**Inputs:** draft explanation, original Studies assets and illustration needs.

**Work:** create `books-study-illustrate`; verify asset provenance and redistribution permission before importing any material, and preserve the Scibly storyboard reference and MIT notice immediately. Translate labels in original assets or redraw the diagrams; add English captions and useful alt text. Keep source files for editable diagrams.

**Result:** readable diagrams embedded beside the relevant explanation.

**Check:** render and visually inspect the actual final assets at ordinary and narrow reading widths. Verify meaning and label readability. File existence or valid SVG/XML alone is not visual verification. Do not copy book illustrations or covers into the example.

### Commit 08 — Add guided practice and independent attempts

**Commit message:** `feat: adapt learner support and worked practice`

**Inputs:** lesson outcomes and the Studies child-learning skill.

**Work:** adapt `books-study-child-learning`. Add a worked example, a similar attempt, optional hint, explanation of the answer and a changed situation that tests transfer. Use the learner profile to decide which supports and depths apply.

**Result:** practice that helps readers explain and use an idea.

**Check:** exercises align with outcomes; hints do not disclose every answer prematurely; the learner can retry; content does not assume that school/year labels are an official syllabus. Do not claim learning gains without learner evidence.

### Commit 09 — Add meaningful optional game episodes

**Commit message:** `feat: adapt learning games with feedback and retry`

**Inputs:** accepted learning outcomes and the Studies learning-games skill.

**Work:** adapt `books-study-learning-games`. Preserve suitable episodes involving photograph preparation, misleading backgrounds and image restoration. Each episode includes a role, goal, choice, consequence, feedback and another attempt. Keep external pedagogy references in author material.

**Result:** voluntary game activities that exercise the lesson's ideas.

**Check:** success depends on understanding, not merely clicking or collecting points. The text works without a game platform or saved progress. A text activity is not described as an implemented interactive application.

### Commit 10 — Let learners make and test something

**Commit message:** `feat: adapt creative projects and unplugged activities`

**Inputs:** Studies creative-projects and unplugged-learning skills; the latest workshops.

**Work:** adapt both skills. Translate the pixel-postcard and paper-card workshops, including the reader's choices, reconstruction, changed input, counterexample and explanation. Permit individual work and optional collaboration.

**Result:** a small learner-created artifact and an understandable way to inspect and improve it.

**Check:** materials and actions are realistic; the activity can be completed without an unseen file or partner; the boundary between a paper rule and trained neural-network behavior is explained.

### Commit 11 — Add and honestly verify optional code

**Commit message:** `feat: add portable code demonstrations with execution evidence`

**Inputs:** relevant first-lesson demonstrations and declared optional stack.

**Work:** create `books-study-code-examples`; translate the C# comments and output where appropriate. Keep essential snippets and explanations in the lesson, with runnable files under code/. Build and run the included demonstrations in a suitable .NET environment; record commands, tool versions and actual results. Make the skill language-neutral; C# is this example's choice.

**Result:** optional demonstrations with an explicit evidence status.

**Check:** distinguish an arithmetic illustration, real inference and training. Missing SDK/model access is recorded as unverified, never as a pass. Fix failures before claiming the sample runs. A real-model extension needs its own input/output contract, asset provenance and observed output; it is not required merely to explain a concept.

### Commit 12 — Verify provenance and the English book references

**Commit message:** `docs: verify source provenance and English book references`

**Inputs:** all example files, original-source evidence and English publisher records.

**Work:** complete SOURCES.md, BOOKS.md and THIRD_PARTY_NOTICES. Record original versus adapted assets, source edition and locators, upstream skill origin/license and link-check status. Include Amazon destinations in the example README and BOOKS.md; keep the learner narrative free of shopping links.

**Result:** a clear attribution trail and a way to obtain the relevant English books.

**Check:** no Russian page number masquerades as an English page number; Amazon links match the named edition or carry an explicit unresolved status; no claim of current price or stock without verification. Retain required MIT notices. Books and external research remain outside the project's licensing claim.

### Commit 13 — Review and publish exactly the first example

**Commit message:** `feat: publish the reviewed first lesson example`

**Inputs:** the final English lesson, skills, source map, diagrams and available execution evidence.

**Work:** create `books-study-review-publication`; reconcile the README and review with the actual artifacts. Check each topic-plan outcome against a concrete lesson section. Record reviewed file hashes or the reviewed pre-release commit, commands and findings. Review the staged public file list and the new repository's reachable history for books, extracts, secrets and unintended private material.

**Result:** one published example with clear evidence and remaining limitations.

**Check:** exactly one complete example lesson is included; public project text is English; links and relative references resolve; original assets are readable; claims about code, inference and learning match evidence. A material unresolved accuracy, rights or privacy issue blocks the affected publication. Optional unexecuted code must be labeled clearly or excluded from a claim of an executable example.

### Commit 14 — Prove that another book set can use the same workflow

**Commit message:** `docs: demonstrate replacing the book set without rewriting skills`

**Inputs:** the published skills and a tiny original synthetic fixture or openly licensed alternative source.

**Work:** add the replacement-demo metadata and a short walkthrough: supply books locally, register them, inspect coverage, build a route, select a topic and validate the brief. Use different subject labels and a different book count. Update workflow.md and the public skill catalog.

**Result:** an observable demonstration that the system is reusable.

**Check:** no title, source filename, page number or C# requirement is hard-coded in the reusable skills; missing inputs are reported honestly; stale evidence from the ML set is not reused. The demonstration stops at the processing contract and does not publish a second full lesson.

## 6. English books and purchase destinations

The first image lesson uses the first three books. The fourth belongs to the broader supplied collection and is not presented as a source for the image lesson.

| Role | English book and authors | Publisher record | Amazon destination |
| --- | --- | --- | --- |
| First lesson | Machine Learning Bookcamp: Build a Portfolio of Real-Life Projects — Alexey Grigorev | https://www.manning.com/books/machine-learning-bookcamp | https://www.amazon.com/dp/1617296813 |
| First lesson | Deep Learning from Scratch: Building with Python from First Principles — Seth Weidman | https://www.oreilly.com/library/view/deep-learning-from/9781492041405/ | https://www.amazon.com/dp/1492041416 |
| First lesson | Deep Learning Illustrated: A Visual, Interactive Guide to Artificial Intelligence — Jon Krohn, Grant Beyleveld, Aglaé Bassens | https://www.informit.com/store/deep-learning-illustrated-a-visual-interactive-guide-9780135116692 | https://www.amazon.com/dp/0135116694 |
| Broader collection only | Quantum Computing for Everyone — Chris Bernhardt | https://mitpress.mit.edu/9780262539531/quantum-computing-for-everyone/ | https://www.amazon.com/dp/0262539535 |

Publisher records were inspected on 2026-11-30. Amazon destinations are ISBN-based product links; live product-page availability was not independently confirmed in this planning pass. Verify the actual destination and edition during Commit 12. The O'Reilly URL identifies an online edition; do not confuse its identifier with the print edition. No affiliate parameters are added.

## 7. Prompt contract and review discipline

The bookset prompt accepts the selected bookset, private source mappings, learner profile, intended outcome and requested mode. It produces source coverage and a learning route before choosing a lesson. The topic prompt accepts that route and produces only the requested plan, lesson or revision.

Both prompts require explicit evidence for sources, observed results and unresolved gaps. They must not fill missing book access with confident imagined chapter content. A revision fixes one identified problem and checks that the correction preserved other outcomes.

Project-management references requested by the user were consulted at `lubochka/llm_mvp_core`, branch `codex/dpo-implementation`:

| Skill file under docs/skills | Use in this plan | Observed Git blob |
| --- | --- | --- |
| architect-behavior-classifier-SKILL.md | Separate the present planning/bootstrap request from later implementation; choose a concrete portable structure. | a265ef876b78bd4581841c672ae25e16533006e3 |
| phase-planning-SKILL.md | Give each commit inputs, outputs and an acceptance boundary. | b1a406b6e230a0d2704bd64ccfa31ff678a277c6 |
| plan-review-SKILL.md | Check scope, dependencies, paths and coverage rather than accepting file presence. | 9d7f062b684d16fc041a675189003721ef6bb60b |
| prompt-patch-authoring-SKILL.md | Target specific prompt failures and preserve correct behavior. | 063fe9ca26b2a7921279dd803db91ac4e2551c2c |
| output-readability-gate-SKILL.md | Explain the meaning of steps and evidence in human language. | bc896fe2aca7007c8cab0b0f44cb647f587bcbf2 |

These references inform the management method; the public workflow must not require access to that repository. Extract independently written, relevant guidance after checking provenance; do not copy its entire governance system, private paths or unrelated DPO execution requirements. This plan does not claim exhaustive review of those large files.

## 8. Working and publication rules

**Before every public commit**, starting with the initial workspace, inspect the complete staged file list and content. Publish only original or redistribution-authorized material; retain required third-party notices immediately. Exclude books, extracts, copied book illustrations, secrets and private paths. Resolve a material issue before that commit becomes public. Draft labels do not make a public commit private. Commit 13 repeats the complete review; it is not the first publication check. Apply the same rule to all later corrections and release assets.

Work on main. Before every write, read the current file or branch state and preserve concurrent changes. Direct GitHub writes create commits in the remote branch; do not describe them as a local git push. If main is protected, use the user's permitted pull-request fallback, merge and delete the temporary branch; do not leave the result on an unapproved branch.

For each working request, use at most five rounds, at most five tool invocations per round, at most three minutes per round and ten minutes overall. Save every round that changes files as a remote commit and give a short intermediate summary. Batch only independent reads; keep dependent writes sequential. A time or access boundary leaves a truthful checkpoint, not an invented completion.

The fourteen migration commits are implementation milestones across future bounded requests, not fourteen execution rounds in this planning request. Each future commit should explain what changed in the processing of a book set and how that result was checked.

### Completion criteria for the migration

- Public books-study exists with main and the declared license.
- Source books, extracts and private history are absent from every reachable public commit.
- Twelve planned reusable skills and their documented dependencies exist and are readable without private access.
- Input templates support replacement, addition and removal of books and explicit missing-source states.
- The source map accounts for breadth, overlaps and gaps before lesson selection.
- Exactly one complete example lesson is published in English.
- Its references identify the actual editions and include the requested Amazon destinations.
- The review covers the published lesson version and reports only checks actually performed.
- The alternate-bookset walkthrough succeeds without editing the reusable skills.

### Independent review of this first plan

A separate reviewer checked the fourteen-step dependency order, all twelve skill creation assignments, first-example limit, English edition/page handling, book replacement, license boundaries and completion claims. The review found that the public-content check needed to run before every commit, rather than first at Commit 13. This revision adds that rule to Commit 01 and this section, and requires provenance and notices before imports in Commits 06 and 07. This is a plan review, not an execution or learner-validation result.

## 9. Current access and delivery status

The owner created `lubochka/books-study` as a public repository. Its visibility and main default branch were verified on 2026-11-30. This plan is now maintained at `docs/migration-plan.md` in the destination repository.

The original planning work was saved in cs_studies/main in commits `5b096b413a6eabc828990d49a2573cf8bdbf7ee7` and `fb86485eef41aa6f567e07125c1205758a4d8fc5`. The source plan will become a pointer to this canonical public copy.

Current delivery scope is the prepared English plan and the initial project foundation: license, repository instructions, publication policy, metadata-only book placeholders and reference purchase links. The twelve skills, English first lesson, visual checks and code execution are subsequent migration work and are not claimed complete.

No source books, extracted book text, private repository history or later lesson material are included in this transfer.
