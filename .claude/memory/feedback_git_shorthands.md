---
name: feedback-git-shorthands
description: User-defined shorthand git commands and branching workflow preferences
metadata:
  type: feedback
---

User has defined the following conversation shorthands for git operations:

- **gitbranch [name]** → create and switch to a new branch with the given name
- **gitmerge** → merge the current branch
- **gitcommit** → commit current staged changes

**Branching rule:** User always dictates when to create a branch. However, if a requested change touches a significant amount of code, recommend creating a new branch first before proceeding.

**Why:** User wants predictable, explicit control over git workflow without having to spell out full commands each time.

**How to apply:** Whenever user types one of these shorthands, execute the corresponding git operation. For large changes, proactively suggest a new branch with a descriptive name before starting work.
