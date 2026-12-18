#Gym Tracker

A C# .NET  gym workout tracker that lets users log exercises, calculate total workout volume and track personal bests.

## Features
- Log exercises with sets, reps and weight
- Calculate the total volume lifted in a workout (sets × reps × weight)
- View your personal best for any exercise
- Input validation (no empty names, negative weights or zero sets/reps)
- Supports bodyweight exercises (0 kg)

## Tech Stack
| Area | Technology |
|---|---|
| Language | C# |
| Framework | .NET 8 |
| Testing | xUnit |
| CI/CD | GitHub Actions |
| Project management | GitHub Projects, Issues, Milestones |

## Project Structure
```
GymTracker/
├── .github/
│   ├── ISSUE_TEMPLATE/        → user story and bug report templates
│   ├── workflows/ci.yml       → build and test pipeline
│   └── pull_request_template.md
├── src/GymTracker/            → application code (Exercise, WorkoutLog)
├── tests/GymTracker.Tests/    → xUnit unit tests
├── CONTRIBUTING.md
├── CODE_OF_CONDUCT.md
├── SECURITY.md
└── README.md
```

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download)

### Workflow
```
feature -> PR -> develop -> PR-> main -> tagged release (v1.0.0)
```
1. Pick an issue from the project board and move it to **In Progress**.
2. Create a feature branch from `development`.
3. Commit small changes using Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `ci:`).
4. Open a pull request into `development` and link the issue with `Closes #<number>`.
5. CI must pass and the PR must be reviewed before merging.
6. At the end of a sprint, `develop`ment is merged into `main` via pull request and tagged as a release.

### Branch Protection
`main` and `development` are protected by a ruleset:
- No direct pushes — pull requests required
- Force pushes and branch deletion blocked
- CI status checks must pass before merging

## Project Management
Work is planned on the **GitHub Project board** using Agile practices:
- **User stories** for every issue, with acceptance criteria
- **Definition of Ready (DoR)** and **Definition of Done (DoD)** on every issue
- **Sprints** using the project's Iteration field
- **Milestones:** Setup & Backlog, Core Features & Testing, v1.0 Release
- **Labels** for type (`feature`, `bug`, `testing`, `docs`, `devops`), priority

### Definition of Ready
- User story is clear and understood
- Acceptance criteria are written
- Estimated and prioritised
- Dependencies identified
- Assigned to a sprint/milestone

### Definition of Done
- Code written on a feature branch
- Unit tests written and passing
- CI pipeline passes
- Pull request reviewed and merged into `development`
- Documentation updated if needed
- All acceptance criteria met

## Contributing
See [CONTRIBUTING.md](CONTRIBUTING.md).

## Security
See [SECURITY.md](SECURITY.md) for how to report vulnerabilities.

## Licence
This project is licensed under the MIT Licence — see [LICENSE](LICENSE).
