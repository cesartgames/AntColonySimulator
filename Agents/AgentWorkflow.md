# Agent Workflow

## Task setup

Every assignment states the goal, acceptance conditions, owned files, dependencies, and verification expected. Keep one owner per file. Agents must not edit overlapping files at the same time unless the Lead Developer establishes an explicit coordination plan.

Use a separate branch or worktree for implementation tasks when the environment supports it and parallel edits would otherwise collide. Phase 0 documentation drafts may use separate files on the shared branch.

## Work and review

Agents should make the smallest change that satisfies the assignment. Do not start gameplay before the Phase 0 approval gate. Do not change public interfaces without coordinating with the Lead Developer.

The Lead Developer reviews the diff, validates dependencies and project status, runs relevant checks, and integrates only after failures are addressed or explicitly recorded.

## Required report

At completion, every agent reports:

1. Work completed.
2. Exact files changed.
3. Dependencies or assumptions.
4. Tests and checks run, with results.
5. Failures or limitations.
6. Remaining tasks and open questions.

Agent progress is shown separately from overall project completion. A completed agent assignment does not count as an implemented or verified gameplay feature.
