# First worked example: migration brief

This document describes the one example selected for the initial public release. Its subject, books and activities are example choices. The reusable workflow is described in the [general migration plan](../migration-plan.md).

## Selected lesson

Adapt the first Studies lesson about recognizing and creating images. The source begins with a small shop organizing photographs, then develops the ideas at several depths. It includes original illustrations, optional activities and small C# demonstrations. Those language and activity choices belong to this example.

The migration input is the owner's existing first image lesson. Before authoring, place an authorized copy and its supporting assets in the ignored local workspace and record its exact version there. The public example must include all original or permitted explanations, activities and assets needed to use it. A contributor without that input can still use the reusable workflow with their own books; reproducing this selected adaptation requires its input to be supplied.

Publish the completed English adaptation under `examples/first-lesson/`. Do not migrate subsequent lessons or the private repository history.

## English book references

The first three books are the source collection for this example. The fourth is part of the original broader collection and is not represented as a source for the image lesson.

| Role | Book | Publisher | Amazon |
| --- | --- | --- | --- |
| Lesson source | Machine Learning Bookcamp: Build a Portfolio of Real-Life Projects — Alexey Grigorev | [Manning](https://www.manning.com/books/machine-learning-bookcamp) | [English print edition](https://www.amazon.com/dp/1617296813) |
| Lesson source | Deep Learning from Scratch: Building with Python from First Principles — Seth Weidman | [O'Reilly](https://www.oreilly.com/library/view/deep-learning-from/9781492041405/) | [English print edition](https://www.amazon.com/dp/1492041416) |
| Lesson source | Deep Learning Illustrated: A Visual, Interactive Guide to Artificial Intelligence — Jon Krohn, Grant Beyleveld, Aglaé Bassens | [InformIT](https://www.informit.com/store/deep-learning-illustrated-a-visual-interactive-guide-9780135116692) | [English print edition](https://www.amazon.com/dp/0135116694) |
| Broader collection only | Quantum Computing for Everyone — Chris Bernhardt | [MIT Press](https://mitpress.mit.edu/9780262539531/quantum-computing-for-everyone/) | [English print edition](https://www.amazon.com/dp/0262539535) |

Publisher records were checked on 2026-11-30. These are ISBN-based Amazon destinations. Direct Amazon retrieval was blocked, so live product-page availability and prices were not verified. The O'Reilly link identifies an online edition, which differs from the print identifier. See the public example's references for the edition records.

## How to adapt the example

Build its task-to-solution map first: identify the real image-related tasks, every required outcome, explanation depths, algorithms and code levels. Check the full solution, including improvements and their limits. Translate and edit the explanation for an English reader. Preserve its connected explanation and original learning activities where they still serve the lesson goal. Translate diagram labels, captions, hints, answers and relevant code comments. Keep necessary explanations on the lesson page; place the bibliography and purchase links in the example overview and author references.

Do not copy book pages, book illustrations, lengthy passages or source PDFs. Keep the books as local inputs and publish metadata placeholders. Retain required licenses and credits for any permitted third-party material.

Track the actual source edition. References to pages in the Russian editions must not be relabeled as pages in the English editions. Verify chapter or page correspondence, or record the English locator as unverified.

## Evidence that must be refreshed

Earlier source reports described older versions of the lesson. They do not establish that the new English text is reviewed or that its demonstrations run. The current source includes a completed synthetic training run and saved generator output. Preserve that evidence while keeping real-photo evaluation and the unsuccessful GAN outcome explicit.

Review the English explanation, activities and rendered assets. For newly implemented or computationally changed code, compile and run the affected program in the declared environment and record the actual result. When translating an already executed source without changing its computations, preserve the original evidence and identify it as inherited; do not repeat training merely to publish. Keep an illustrative calculation, model inference and model training distinct. Do not claim effectiveness with real learners from editorial review alone.

## Current state

The [English lesson and continuation package](../../examples/first-lesson/README.md) are published. The package includes the expanded lesson, five teaching SVGs, a real C#/.NET training lab, two saved-output SVGs, unchanged numerical result files, the preparation plan, continuation prompt, references and review. The source lab was built and run; its execution is preserved without a publication rerun. Full named-architecture coverage, real-image validation and successful GAN generation remain open.

## Preserve the current curriculum and continuity decisions

Use the latest substantive source lesson and corrections supplied by the owner, rather than a stale snapshot. Keep the broader curriculum as planned work: image tasks; distinct text tasks such as classification, generation, translation and dialogue; representations and restoration; sequential decisions; forecasts and classification; and later speech, music, temporal-data and project options. Connect data preparation, training mechanisms, evaluation and improvements to the tasks that need them. This is not a claim that further lessons have been completed or approved for initial publication.

Preserve the explanation's logical continuity. For example, locating an item in a photograph gives a rectangle; cropping that rectangle can still retain background around the item. Replacing that background motivates a decision for each pixel and then a mask. Coordinates and mask values should develop that same task, with any change of object introduced explicitly. A short operation selecting a supplied score does not by itself demonstrate image recognition.

For computational algorithms, provide three meaningful code complexity levels and verify the complete parent task at each level. Small explanatory fragments support these levels without replacing their integrated results.
