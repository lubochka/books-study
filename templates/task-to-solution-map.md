# Task-to-solution map

Copy this record into your collection's local work folder. Use one task record per concrete task and cross-reference shared methods. It is a planning and review template, not an automated proof of completeness.

## Person and everyday situation

Describe who needs a result, the situation they encounter and why the outcome matters. State the scope and learner's starting knowledge. Do not start with a list of algorithms.

## Concrete task

- Task name and intended result:
- Inputs or available evidence:
- Required outputs or decisions:
- Constraints that must remain true:
- Failure, boundary and ambiguous cases:
- Success criteria and how to check them:
- Source support and known gaps:

Give each requirement a short descriptive name. If scope changes, retain the reason and review the consequences.

## Related tasks and chapter

Name the other tasks this one belongs with and explain the shared purpose or prerequisite. A shared algorithm alone does not establish a useful chapter.

## Solution approaches

Describe the simplest useful approach, alternatives and why each fits the task. Identify assumptions and limitations. Name all methods needed for the whole solution. A task may combine methods; a shared method may serve several tasks.

## Explanation depths

For every promised depth, state:

- Starting knowledge and prerequisites.
- What the learner should understand or do.
- The explanation and worked example that establish it.
- The task requirements covered at that depth.
- What technical detail is postponed to a deeper level; explain how every promised outcome, constraint and failure case remains covered at the current level.
- Actual file and section, plus review evidence when available.

For computational algorithms in scope, provide at least two meaningful depths. For other subjects, choose appropriate depths based on the learner and task.

## Algorithms, concepts and improvements

For each selected item, record:

- Its role in this task and any other linked tasks.
- Input, output, operation or reasoning, assumptions and limits.
- Explanation at each applicable declared depth.
- Source edition and location; whether the supporting explanation was inspected.
- The implementation or other realization and the requirements it covers.
- Disposition: covered, deferred, unsupported or outside scope, with a reason.

Foundational explanations need an explicit connection to task-relevant reasoning. A passing book mention is not complete source coverage. Unmapped items remain unresolved.

For each improvement also identify the baseline, the requirement it fails or handles poorly, the proposed change, expected benefit, tradeoffs, comparison cases and actual evidence. Check that other requirements remain satisfied.

## Code complexity or other realization

Decide applicability for this task and explain the reason.

For a computational algorithm, declare at least three meaningful code complexity levels. For each, record the explanation depths it supports, language and dependencies, entry point, input and expected output, execution instructions, covered requirements and known limits. Use real content references once written.

An intentionally small illustration may cover only part of the task. Label that part, and identify the integrated solution that covers all promised requirements. Increasing complexity does not establish improvement.

For noncomputational work, identify the actual worked reasoning, procedure, interpretation or demonstration. Explain why code is inapplicable. Missing code, tools or time are gaps, not applicability reasons.

## Completeness at each level

At each declared explanation depth and code level, collectively cover every applicable parent requirement with an integrated worked solution and evidence at that level. Partial demonstrations support a level but cannot count as a completed level. Postponement may reduce technical detail, not silently remove required outcomes, constraints or failure cases.

For computational work, the three code levels can progress from a transparent solution on small inputs, to a working method on manageable data, to an integrated application. Show expected results and a changed-input case. Distinguish an implementation from a library call. Each level still needs its complete parent task result.

## Coverage evidence

Repeat this table for each promised level or use explicit level names in each row. Add one row per parent requirement and child contribution as needed. Several rows may jointly satisfy one requirement.

| Parent requirement and level | Explanation and method | Code or other realization | Evidence and expected result | Observed result and remaining gap |
| --- | --- | --- | --- | --- |
| Replace with a specific requirement | Actual section after writing | Actual file, entry point or worked procedure | Check that would demonstrate this requirement | Planned / written but unverified / verified / missing, with evidence |

Track source support separately from solution correctness. A source reference does not prove the implementation works. A successful code run does not establish that all requirements are met.

## Practice and feedback

For each learning outcome, identify an activity, useful hints, worked answer or assessment criteria and a further attempt. State which requirements it checks. Include a changed situation that tests understanding beyond copying the example.

## Final review in both directions

Upward: trace every explanatory unit, algorithm, improvement and implementation to a concrete task and its purpose.

Downward: trace every requirement of each parent to actual content and behavior below it at every promised level. Confirm assumptions, constraints and failure cases survive the transitions.

For example, an illustrative task might require a route that meets both a journey-time limit and a fare limit. An implementation finding the fastest route has not covered the fare requirement. A prose mention of fares or a link to a future section cannot close that gap.

Record the inspected version, checks actually performed, findings, fixes and remaining limits. Refresh affected evidence after any source, scope, explanation or implementation change. Do not infer learning gains from editorial review.
