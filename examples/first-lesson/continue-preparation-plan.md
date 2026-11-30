# Continuing this example: preparation plan

English adaptation, 30 November 2026.

This plan applies the general books-study method to the learning project introduced by the [image lesson](LESSON.md). It translates the owner's supplied Russian architecture revision and reconciles its older eleven-step sequence with the current [twelve-step migration plan](../../docs/migration-plan.md). It describes how to prepare the remaining learning material; it does not claim that the later chapters, algorithms or code levels have already been completed.

Use the books and continuation prompt linked from the [example overview](README.md). Required project instructions are available through the [local skill index](../../.agents/skills/README.md). No private repository access is required.

## Current image-topic evidence and continuation

The source update on 30 November 2026 substantially expands the explanations and adds a real C#/.NET training lab. The publication package includes that update and its preserved execution evidence. The [coverage review](review.md) is the current record of what remains open.

The lab trains five small models: a CNN, a regressor for one box, a pixel classifier, a supervised conditional generator and a GAN. Source-run evidence records CNN accuracy changing from 49% to 99%, mean box IoU of approximately 0.6584, mask Dice of 1.0 and supervised-generation Dice of approximately 0.9977. These are results on synthetic 8×8 rectangles. The same generating process is used for evaluation, geometry can repeat, and foreground/background brightness ranges do not overlap. They do not establish performance on catalog photographs.

The GAN completed 18,000 training steps but produced unsatisfactory blotchy images. Preserve that result as an unsuccessful experiment; a completed run must not be relabeled a successful solution.

### Prepare the next work from the remaining task requirements

Unless the reader chooses a different goal, use the continuation prompt to address an open image-topic requirement before beginning another topic. Each bounded step must connect the real task, explanation depths, algorithm, code levels and observed result.

| Task to complete | Existing foundation | Required continuation |
| --- | --- | --- |
| Choose product categories from photographs | CNN mechanism, worked LeNet-like/AlexNet-like teaching variants, other architecture explanations and a trained small CNN. | Separate verified paths for LeNet, AlexNet, VGG, ResNet, Xception and transfer learning, with real-image preprocessing and evaluation. |
| Locate products in a shared photograph | Learned box-head explanation, IoU/NMS and a regressor for one synthetic shape. | R-CNN, Fast R-CNN, Faster R-CNN and YOLO paths; multiple objects, annotation, misses, duplicates and task-appropriate evaluation. |
| Preserve clothing contours and separate instances | Mask prediction, U-Net and instance-segmentation explanations; a simple trained pixel classifier. | U-Net and instance segmentation on appropriate photographs, with boundary checks and separate masks for separate items. |
| Understand parts and pose | Capsule vectors and one complete numerical routing cycle, with a changed-proposal exercise. | Complete routing code, capsule-network training and a controlled pose/rotation experiment. |
| Generate or transform an image | GAN mechanism, worked StackGAN condition/KL calculations, failed toy GAN and a supervised conditional generator. | Useful generation; full pix2pix, CycleGAN and StackGAN paths using their own data and conditioning contracts. |
| Improve an observed error or resource limitation | Explanations and small calculations for augmentation, regularization, normalization, initialization and optimization. | Controlled comparisons on the same original task, with baseline, held-out data, benefits, tradeoffs and retained requirements. |

Do not substitute one generic model for every architecture in a row. Keep each assigned method's disposition and levels visible. A successful full-project build does not establish that every standalone instructional snippet compiles.

The imported source execution and a fresh execution in a reader's environment are different evidence records. Do not retrain merely to republish existing results. When the next task actually changes an implementation, verify the affected behavior and record its new outputs.

## Current explanatory coverage and next commits

Read the [newest explanation validation](explanation-validation.md) and its [current remaining tasks](explanation-validation.md#current-remaining-tasks). The preceding audit is preserved as history. Use the local [lesson-validation skill](../../.agents/skills/books-study-validate-lesson/SKILL.md), [child-learning guidance](../../.agents/skills/books-study-child-learning/SKILL.md) and [learning-evidence notes](../../docs/skills/learning-evidence.md).

### Work now present in the lesson

| Earlier work item | Result now available | Remaining boundary |
| --- | --- | --- |
| Trace classification architectures through a worked input | Full shape paths and selected parameter counts for LeNet-like and AlexNet-like teaching constructions, with changed-input questions. | These specified modifications do not establish every original architecture or a separate executed model. |
| Explain one capsule routing cycle | Proposals, softmax coefficients, sums, squash, agreement updates and the beginning of the next cycle; an independent changed proposal. | Complete routing code, learned capsule behavior and task evaluation remain required. |
| Explain how a text condition guides generation | Mean, standard deviation, sampled condition, two-stage role and simple KL calculations. | Full StackGAN implementation, training and generated-image checks remain required. |
| Compare adaptive optimizer histories | Three shared teaching gradients, accumulated values, update tables and a changed-sign exercise. | The chosen histories/settings are manual examples; training comparisons need their own runs. |
| Explain training improvements through concrete operations | Annotation reflection, L1/L2, dropout means, normalization, initial scales and epoch decisions. | Their benefit on the catalog task has not been measured. |

### Planned continuation commits

Each row below is future work with its own acceptance evidence. Choose a bounded step without removing the other obligations.

| Planned commit | Real task and required work | Acceptance evidence |
| --- | --- | --- |
| Trace detectors through one consistent photograph | Locate products: develop R-CNN, Fast R-CNN, Faster R-CNN and YOLO intermediate representations and their selected output formats. | Traceable region/proposal/features/box/category steps, method differences, changed case and error checks. |
| Explain region alignment for separate object masks | Preserve each item's contour: develop RoIAlign in its detection and instance-segmentation task. | Exact coordinate conventions, sampled/interpolated values, mask connection and a checkable changed region. |
| Define each original architecture and its teaching variant | Recognize products with the selected architecture: specify the required original structure and the differences from the illustrated modification. | Source-supported variant contract, dimensions/operations, required depths, implementation choice and explicit remaining gaps. |
| Implement the assigned method and code levels | Produce classification, detection, segmentation or conditional generation with the required method on appropriate data. | Complete task paths at the assigned levels, recorded runs and useful outputs, including failures. Capsule routing requires its own implementation. |
| Compare improvements on the original task | Address a measured error or resource limitation through one justified change. | Common data/split conditions, baseline, independent evaluation, benefits, tradeoffs and retained requirements. |
| Review continuity and independent application | Help the learner use every assigned method across the promised depths. | Prerequisite, action, worked result, changed case and corresponding code/evidence mapping; repaired transitions and exercises. |

The sequence continues from real tasks through explanations, algorithms, code and observed outcomes. The synthetic lab retains the scope of its own data. Existing source-run evidence is preserved; new execution is required for new implementation claims.

## 1. The result we want to create

A reader arrives with a question from ordinary life: how to find an item in a photograph, understand a review, translate a message, choose a route or estimate materials. The learning book helps the reader understand the task progressively, examine ways to solve it, follow the algorithm and implement it in code at the chosen depth.

Chapters bring together related tasks and useful outcomes. An algorithm's name or a source book's table of contents does not, by itself, determine a chapter. For example, a chapter about handling messages may include routing requests, translation and preparing a reply. Each task needs its own explanation, solution and check. A single heading such as “Text and sequences” does not cover them.

The direction is:

**Everyday situation and desired result → concrete tasks → solution approaches at several depths → algorithms and explanatory concepts at those depths → code at several complexity levels → verification and justified improvement.**

Sources support and extend this sequence. They may include books, papers, official documentation, data and reproducible observations. If the initial collection lacks a necessary explanation, finding another source or checking an original solution becomes an explicit task. The reader's need does not disappear because of the contents of a particular bookshelf.

The design therefore treats the subject, tasks, audience, depth, language, technical environment and sources as replaceable inputs. The reusable rules connect these inputs to a coherent learning book.

### Boundary of the first public release

The initial public release remains a reusable system of skills, instructions and templates plus **one prepared English example about images**. The wider curriculum must account for all selected tasks, but publishing one example does not establish that the other chapters are ready.

This public adaptation is English. Users may choose another language for their own learning materials. C#/.NET, selected explanation depths, named authors and a chosen set of illustrations belong to this example's profile; they are not universal requirements.

The translated lesson preserves the actual scope and limitations of its source. It now includes an executed synthetic training lab as well as illustrative calculations. That lab does not establish that every named architecture or required implementation level has been completed.

## 2. What we connect, and why

Begin with the book's purpose: who is learning, which tasks they want to solve, what they already know, what result they should achieve and which constraints apply. Build a task map from that purpose. Then select methods, sources and an order of explanation.

| Element | What must be specified | How to check the connection to the next step |
| --- | --- | --- |
| Everyday situation | Who acts, when the need arises and what changes after a solution. | There is a concrete result, beyond a phrase such as “useful in business.” |
| Task | Inputs, required answer, constraints and success criterion. | The approach can produce that particular answer. |
| Chapter | Related tasks or stages of one useful workflow. | All promised tasks are named; a broad heading hides none of them. |
| Solution approach | Ordered actions, a simple baseline and conditions for choosing a more complex alternative. | The contribution of each method to the result is understandable. |
| Method and concepts | An algorithm, model, rule, representation, protocol or explanatory idea. | Its task role, mechanism, prerequisites and limits are stated. |
| Explanation depth | Prior knowledge, the substantive knowledge added and a worked example. | The reader can follow an operation or solve a related case. |
| Code example | What it implements, its input, observable output, complexity and boundaries. | It performs the promised action; execution is evidenced or its unverified status is explicit. |
| Improvement | An observed error, delay, cost or other limitation. | The original and modified approaches are compared under consistent conditions. |
| Source | The claim supported, the depth of support and the edition or version. | The content is sufficient; the existence of a link alone is insufficient. |

These connections are many-to-many. One algorithm can help with several tasks, and a task can have alternative algorithms. A shared explanation can be reused, but each application must explain its own inputs, results and limits. Readers should not have to assemble essential explanations by following references.

A prerequisite also needs a purpose. For example, a computational graph helps explain how parameter changes are calculated, which supports training a model for a chosen task. Do not invent a separate industrial application for every formula or teaching algorithm. Instead, explain the path from **prerequisite → necessary solution step → real-world task**.

## 3. Two related dimensions of depth

### 3.1. Explanation depth

Define levels by the knowledge they add and the prerequisites they use. Choose headings that identify the question or the deeper reasoning being developed.

For each included method, develop the explanation through these steps:

1. Understand the task, the required answer and one observable solution principle.
2. Follow a concrete example: the data received, the operations performed and why they help.
3. Examine intermediate representations and calculations; distinguish inputs, settings, learned parameters and results.
4. Understand the algorithm's mechanism, assumptions, error assessment and limitations.
5. Compare approaches, explain a choice and evaluate an improvement.

Split difficult transitions into smaller steps. An introductory explanation must preserve its assigned meaning in simple language. It must not become a long story about a program's usefulness. A deeper explanation develops the earlier solution rather than jumping to an unrelated subject.

The current image example uses question and depth headings. Each section develops manageable steps from a familiar action through its meaning to notation and a worked calculation. For example, changes in loss lead to a derivative through a table, ratios of changes and their limit.

### 3.2. Code complexity

Explanation depth and program complexity are different dimensions. A short library call may perform a complicated method without explaining its internals. A large program does not guarantee a meaningful or deep example.

Plan at least three meaningful code levels for each algorithm included in the technical curriculum:

| Code level | What it should demonstrate | What it does not establish by itself |
| --- | --- | --- |
| Transparent solution on small inputs | Traceable operations, expected results and a changed-input example, assembled into a worked solution of the assigned task. | Suitability for arbitrary data volumes or real-world conditions. |
| Working method on manageable data | An implementation, or explicitly identified use of an existing implementation, with input preparation, output and success and failure cases. | The internals of a library unless they are implemented or explained. |
| Integrated task solution | The path from the task's original inputs to useful output, quality checks and handling of the agreed errors. | Suitability for all possible operating conditions. |
| Comparison and improvement, when assigned | A baseline, a specific change and measurements of results and costs. | An improvement without an observed comparison. |

Small fragments demonstrating one operation remain valuable within these levels. **A fragment is not a completed level.** At every declared explanation depth and code level, the material must collectively cover every applicable parent requirement, with an integrated worked solution and evidence at that level. Reducing technical detail cannot silently remove a promised outcome, constraint or failure case.

This clarification follows the current public migration plan. The older source revision described a traceable fragment as its first code stage; here it is explicitly distinguished from a fully covered learning level.

For every task–algorithm pair, record the required levels and where they are explained, implemented and checked. Shared components may serve several tasks, but each task retains its own input, result and checks.

A noncomputational subject may need an argument analysis, experiment or practical procedure instead of artificial code. That is a different project profile. For this technical curriculum, promised code levels are mandatory. A missing example remains unfinished work.

### 3.3. Continuity between paragraphs and levels

Every transition should answer: **Which goal, discovered problem or limit of the preceding result makes the next step necessary?**

Keep the same object and context while they support the explanation. When they change, introduce the reason and connection. Words such as “this,” “now” and “return to” must have an identifiable reference in the preceding text. A heading does not replace a transition.

An unacceptable transition is a bag's bounding box followed by “return to the blue T-shirt” when the T-shirt has not been introduced. A connected explanation first establishes a photograph containing both items. The T-shirt's rectangle still includes table pixels; a white background requires a decision for each pixel; this motivates a mask. Coordinates and mask values then explain those same actions.

## 4. Completeness: each lower layer must fulfil the promise above it

Identifiers and arrows alone are insufficient. The coverage record needs the situation, task and criterion, chapter, solution approach, method or concept, explanation depth, required knowledge, example, code level, expected behavior, check and source. A readable description comes first; identifiers assist verification.

Use the public [task-to-solution template](../../templates/task-to-solution-map.md).

### Review from the task down to the result

List every required outcome and condition for each promised task. Identify the explanations, methods, examples and programs covering each one. Selecting the maximum of supplied scores only demonstrates label selection. A claim of photograph recognition also needs a path from the image to those scores, an appropriate model and a checked result.

Review every task in a chapter, not only the easiest demonstration. Review the full assigned scope of every level. A sequence of understandable fragments does not compensate for a missing mechanism.

### Review from each element back to its purpose

Every algorithm, formula, exercise, improvement and code fragment needs a path to a concrete task. Explain why it is needed, what it changes and how to check it. An element without a role must be connected, deliberately moved to reference material or recorded as a scope question. Never silently discard a user requirement or significant source material.

Prepare an application record for each algorithm: relevant real-world tasks, typical conditions, inputs and outputs, reasons the method fits and its limitations. Do not attribute every task in a subject to one algorithm. Within each task, show a reasonable simple baseline and the reason for moving to a more complex approach, when necessary.

Every improvement follows **observed limitation → hypothesis about the cause → change → comparison → conclusion**. “Use a bigger network for quality” is insufficient without a specific problem and a way to assess the change.

### Evidence states

Distinguish planned, merely named, explained, worked through, implemented, and executed with checked results. These are not one automatic ladder. A library model can run without its mechanism being explained, while a mechanism can be explained without execution.

Record content coverage and actual verification separately for each relationship. A chapter is complete only when all required outcomes reach their required states. Missing supporting work keeps the corresponding parent promise unfinished.

Do not generate every possible combination of tasks, ages and algorithms. First identify the necessary combinations and justify them; then check all of those combinations. Every selected method and promised task must have a complete path.

### The removal check

Mentally remove the source title: is there still a meaningful chapter about a person's task?

Remove the everyday story: does substantive knowledge remain?

Remove the invented scores from the recognition example: is there still a working path from a photograph to an answer?

These checks expose a structure dependent on one book, a story without knowledge, and a final operation presented as a complete solution.

## 5. Applying the method to this example's future curriculum

The general workflow does not depend on these topics. The following map preserves the selected content for this example's subject. Keep the first five directions in the chosen order. Derive final chapter titles from tasks rather than model families.

| Direction and purpose of future chapters | Distinct tasks that need their own treatment | Methods and ideas to connect to those tasks |
| --- | --- | --- |
| Images: find, separate, create and transform | Categorize an item; locate several objects; separate a background; create an image; transfer appearance; restore a photograph; transform video. | Classifiers, convolutions, transfer learning, detectors, segmentation and generative methods; result quality and the limits of restoration. |
| Text: understand a message and help with a reply | Route requests; assess a review; compare meaning; translate; continue text; complete a query; answer questions and hold a dialogue; recover missing words. | Text representations, sequences, encoders and decoders, attention, transformers and other approaches appropriate to each task. |
| Representations and restoration: preserve what matters | Create a compact description; restore a damaged input; obtain useful features; compare objects. | Representation methods, autoencoders and selected alternatives. Similar representations alone do not establish a complete search or clustering solution. |
| Choosing actions: achieve a result through a sequence | Choose an action from a state; assess accumulated results; learn a strategy in an environment. | Q-learning, DQN, experience replay, policy methods and Actor-Critic as alternatives for assigned tasks. |
| Predictions and categories: make a supported decision | Predict a number; assign a category; handle a rare case; choose an action threshold; explain a prediction. | Regression, trees, forests, boosting and neural networks, compared with a common criterion for the same task. |
| Later directions | Recognize and synthesize speech; create music; forecast a sequence of observations; complete an independent project. | Separate tasks, adequate sources and executable solution paths. A brief mention does not cover a detailed lesson. |

Explain data cleaning, missing values, categories, features, labeling, representation learning, forward computation, loss, backpropagation, computational graphs, automatic differentiation, data validation, prediction explanation and application behavior where the task requires them. Shared foundations may have their own chapters, but those chapters retain applications and links back to concrete tasks.

Initialization, normalization, regularization, dropout, data augmentation, optimization, architecture changes, memory use and training speed each need a specific reason for use and a check of their effects. One row labeled “model improvement” does not cover them.

Quantum computing is a separate subject profile and is not a source for the image lesson. If included later, distinguish established tasks, investigated applications and teaching prerequisites. Search, factorization, physical-system simulation, information transfer, key distribution and error correction must not acquire fictional everyday deployments merely to provide a story. A teaching algorithm may honestly serve as a prerequisite, with its later connection explained.

Use the existing algorithm and topic inventories as source inventories. During migration, assign each significant item a task, role, chapter, depth and code path, or an explicitly justified research queue. Source inventories are not ready-made tables of contents for the authored book.

## 6. Scenarios for checking the general architecture

### One photograph, several different results

The goal is to prepare product cards. A photograph of one T-shirt needs a category. A shared photograph of the T-shirt and a bag first requires locating the separate items. A box identifies a region but retains background near the sleeves. A mask allows the application to replace only the background.

The introductory explanation distinguishes the forms of answer. Later levels examine their numerical representation and labels, then the mechanism producing them, intermediate features and training. Subsequent work compares approaches and errors on new photographs.

Code develops from operations on scores and masks to the selected working method, then to processing the original photograph and checking the product card. Label the boundary of every fragment: a supplied mask demonstrates background replacement, not a segmentation model. Assemble and check the complete assigned task at each declared level.

### A route between two addresses

A person wants a delivery route from one starting point to one destination. Begin by comparing the lengths of two supplied routes. Represent streets as nodes and connections, then explain shortest-path search and its conditions. Supporting code progresses through summing route lengths, searching a small graph and returning a route for input addresses within a stated map, including the absence of a route.

Visiting many addresses, delivery deadlines and traffic conditions are additional tasks with their own methods and checks. An algorithm for a path between two points does not automatically cover them.

### Materials for a job

A person needs to estimate materials for several identical items, respecting measurement units and an allowance for waste. Begin with a proportion. Then explain unit conversion, rounding to purchasable packs and the resulting constraints. Supporting code progresses from one formula to a parts list and a complete order calculation with checks for units, zero values and rounding rules.

The route and materials examples are original portability scenarios. They are not claims about the contents of the supplied books. Neither requires a neural network, training set, particular publisher or C#.

## 7. Continuation through the canonical migration sequence

The [general migration plan](../../docs/migration-plan.md) is the canonical sequence. This example plan explains how to apply it; it does not establish a competing project plan.

The supplied Russian revision described eleven steps and seven book-processing skills. The current public plan adds a distinct implementation step, giving twelve steps and eight book-processing skills. The table below follows that current structure.

| Commit stage | Inputs and work | Reviewable result |
| --- | --- | --- |
| 1. Public foundation | Project settings; main branch, license, notices, local skills and publication rules. | The actual files and status are checked; private materials stay out. |
| 2. Purpose and tasks | Goals and audience; everyday tasks, criteria and constraints, depth profile, then available sources. | Tasks make sense without book titles or algorithm names. |
| 3. Solutions and sources | Task register; methods, prerequisites, improvements and sufficient supporting content. | Every significant item has a role or explicit disposition; gaps remain visible. |
| 4. Chapters and levels | Coverage relationships; grouping by useful outcomes, dependencies, explanation depths and code complexity. | Completeness is checked downward and relevance upward. |
| 5. Lesson brief | A selected task branch; required knowledge, examples, methods, code and criteria. | The author knows what to explain, demonstrate and verify. |
| 6. Connected explanation | Sources and brief; one substantive passage first, then the lesson. | Knowledge is not replaced by a story; transitions remain connected. |
| 7. Implemented solutions | The explanations and task contract; code at declared complexity levels or an appropriate noncomputational realization. | Each promised level has a complete worked result and evidence; fragments are identified as fragments. |
| 8. Practice and feedback | Learning outcomes; an attempt, hints, a worked answer and a changed case. | Activities assess the assigned knowledge with all necessary conditions supplied. |
| 9. Review and correction | Current lesson, code, assets and coverage record. | All required branches, calculations, transitions and execution claims are checked. |
| 10. Publication preparation | Reviewed files, source provenance and editions or versions. | A self-contained package with current evidence, appropriate rights and usable links. |
| 11. First example | The current image lesson, its subject map and example requirements. | One prepared English example; the wider map is not represented as a completed book. |
| 12. Another subject | Different tasks, source types and a depth profile. | A bounded walkthrough follows the same method without rewriting the skills. |

Supporting methods for illustrations, younger learners, games, creative work and physical activities are added when the actual task needs them, between drafting and review. In a technical project, assigned code levels are mandatory. Their inapplicability to another subject does not waive this example's requirements.

The eight planned book-processing skills cover intake, source coverage, curriculum planning, topic preparation, readable lessons, solution implementation, practice, and review/publication. These are distinct from the five management skills already included locally.

Templates should cover the project purpose, task register, learner profile, source catalog and the relationship between task, method, explanation depth and code level. The planning prompt begins with tasks. A book-collection entry point may call that same process.

Specific editions and purchase destinations belong in the [example overview](README.md). They are replaceable sources, not a mandatory book list for the general system.

## 8. Review and limits

Apply the local [architecture](../../.agents/skills/books-study-architecture/SKILL.md), [planning](../../.agents/skills/books-study-planning/SKILL.md), [plan review](../../.agents/skills/books-study-plan-review/SKILL.md), [prompt design](../../.agents/skills/books-study-prompt-design/SKILL.md) and [human communication](../../.agents/skills/books-study-human-communication/SKILL.md) skills.

The reviewer compares requirements, architecture, stages and actual results. Include these failure cases:

- An algorithm without a task.
- A task without a solution.
- A level that contains only a name.
- An improvement without a specific reason.
- A stub presented as an implementation.
- One example presented as coverage of an entire chapter.
- A link substituted for an essential explanation.
- An object or setting changed without a transition.
- A task removed because a source is missing.
- A partial demonstration counted as a completed level.

Save authorized changes to main while preserving concurrent work. Report what was translated, inspected, calculated or executed separately. This plan is a preparation artifact. It does not establish that all chapters, processing skills or programming levels are implemented, nor does editorial review establish learning gains with real students.

## Introduce meaning and mathematical reasoning from the first task

Apply the [local human-communication skill](../../.agents/skills/books-study-human-communication/SKILL.md) when planning, writing and reviewing. Introduce a concept through what it is, why the task needs it and the actions performed with it. Continue with a concrete example, an observable result and the next question. Compare alternatives by explaining each one's properties and contribution to the task.

Mathematics develops alongside the first practical explanation. Start from an operation within the learner's prior knowledge, explain its meaning, introduce the name and notation, and work through a small calculation. In this example, cell coordinates introduce matrix indices, color components introduce vectors and tensors, brightness comparisons introduce dot products, scores introduce softmax, and changes in loss introduce derivatives and gradients. Other subjects select their own necessary concepts and familiar starting actions.

Review each transition for the knowledge it requires. Preserve exact mathematical conditions, valid distinctions and the limitations of a result. A topic remains incomplete when a promised explanation, implementation or task outcome lacks evidence.
