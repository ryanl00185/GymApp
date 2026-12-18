# Contributing to Gym Tracker

## Workflow
1. Pick an issue from the project board and move it to **In Progress**.
2. Create a branch from `develop` using the issue's **Create a branch** option.
   - Features: `feature/<issue-no>-<name`
   - Bug fixes: `bugfix/<issue-no>-<name>`
3. Make small, focused commits.
4. Open a pull request into `development` and include `Closes #<issue-no>`.
5. All CI checks must pass before merging.
6. Use **Squash and merge**.

## Commit Messages
I am using [Conventional Commits](https://www.conventionalcommits.org/):

| Prefix | Use for |
|---|---|
| `feat:` | New features |
| `fix:` | Bug fixes |
| `test:` | Adding or updating tests |
| `docs:` | Documentation |
| `ci:` | GitHub Actions / pipelines |
| `refactor:` | Code changes that don't add features or fix bugs |

Example: `feat: add personal best calculation`

## Definition of Done
An issue is only done when the code is on a feature branch, tests pass, CI is green, and the PR has been reviewed and merged into `develop`.
