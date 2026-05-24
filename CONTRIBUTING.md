# Contributing

## Provenance policy for agent commits

Every agent-authored commit must include accurate provenance in its commit message.

- Use a `Co-Authored-By` trailer for each contributing agent.
- The trailer identity must reflect the agent that made the change and the task note it worked from.
- Do not reuse a prior wave's agent identity for new work.
- If multiple agents materially contribute to one commit, include one trailer per contributing agent.
- If a provenance mistake is discovered after publication, document the correction in the task note and follow up with the coordinator before rewriting public history.

Recommended trailer shape:

```text
Co-Authored-By: <agent name> <agent-id@intent.local>
Task-Note: intent://local/task/<task-note-id>
```

## Historical exceptions

The following commits are explicitly accepted as historical provenance exceptions. They are not evidence of code-quality concerns and should not be rewritten solely for attribution:

- `7bcd83e` — mis-attributed Wave 4 commit.
- `1c481c0` — mis-attributed Wave 4 commit.
- `3beab22` — mis-attributed Wave 5a commit.
- `26b4d69` — mis-attributed Wave 5a commit.