# Describe your books and learner

The templates are editable examples. The intake skill that will process them is planned in the migration; no automated validator is claimed here.

## Register the collection

Copy bookset.json into a named folder under booksets/. Give the collection a meaningful name and each book a distinct identifier. Add or remove records to match your own collection. For a book-based project, supply at least one book. The planned general source catalog will also support articles, documentation, datasets and checked observations without requiring a book.

Fill in the title, author, edition and source language when known. Leave unknown facts as null. A purchase link is optional. Record whether the actual source is available; a title alone does not establish access.

The default redistribution value means you have not established permission to publish the book. It does not describe your right to read your own copy. The project keeps source books private in every case.

## Describe the learner

Copy learner-profile.json into the collection's local working area. Describe the learner's prior knowledge, learning goals, intended depth, language and accessibility needs. Leave optional_methods empty unless a particular method helps the goal.

A collection and profile can describe any subject. English is the publication language of this repository; users may choose another language for their own private materials.

## Supply books locally

Use local-sources.example.json as a guide. Save your actual file mapping under private/ or in the ignored root local-sources.json. Keep real books and extraction work under private/. The example path is illustrative and does not refer to an included book.

A missing file, unreadable scan or uncertain edition must be resolved or recorded before relying on it. Replacing a source requires reviewing its dependent source map and lesson references.

Publicly share only reviewed bibliographic metadata and original or redistribution-authorized learning outputs. Never commit the local mapping, source files or extracts.

## Connect tasks to complete solutions

Use [task-to-solution-map.md](task-to-solution-map.md) from the first planning step. Describe the everyday situation, task requirements, solution approaches, explanation depths, methods, implementations and evidence. Reuse shared methods across tasks without organizing the course around an algorithm list.

For computational algorithms, plan multiple explanation depths and at least three code complexity levels. Mark partial examples clearly and identify the integrated solution. For noncomputational work, state the appropriate realization and why code is inapplicable. Review relevance upward and completeness downward; a filled template alone does not prove coverage.
