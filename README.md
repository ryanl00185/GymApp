# Gym Tracker

A C# .NET 8 console app for tracking gym workouts. Log exercises, calculate total workout volume and track personal bests.

## Features
- Log exercises with sets, reps and weight
- Calculate the total volume lifted in a workout (sets × reps × weight)
- View your personal best for any exercise (case-insensitive)
- List every exercise logged in the session
- Input validation: no empty names, zero/negative sets or reps, or negative weights
- Supports bodyweight exercises (0 kg)
- Bad input in the menu shows an error instead of crashing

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
GymApp/
├── .github/
│   └── workflows/ci.yml           → build and test pipeline
├── IssueTemplate/UserStory        → user story issue template
├── PrTemplate                     → pull request template
├── src/
│   ├── GymTracker.csproj          → console app project
│   ├── Program.cs                 → menu / user interface
│   ├── Exercise.cs                → exercise model
│   └── WorkoutLog.cs              → workout logic
├── tests/
│   └── GymTest/
│       ├── GymTrackerTests.csproj → xUnit test project
│       └── WorkoutLogTests.cs     → unit tests for WorkoutLog
├── CONTRIBUTING.md
├── CODE_OF_CONDUCT.md
├── SECURITY.md
├── LICENSE
└── README.md
```

## Getting Started

### Prerequisites
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the app
From the top folder of the repo:
```
dotnet run --project src/GymTracker.csproj
```

### Run the tests
```
dotnet test tests/GymTest/GymTrackerTests.csproj
```

### Example session
```
Gym Tracker 

1. Log an exercise
2. View total volume
3. View personal best
4. List exercises
5. Exit
Choose an option: 1
Exercise name: Squat
Sets: 3
Reps: 10
Weight in kg (0 for bodyweight): 60
Logged Squat: 3 x 10 @ 60 kg
```

## Testing
The `WorkoutLog` class has an xUnit test suite (11 test methods, 17 test cases) following the **Arrange Act Assert** pattern:
- **Normal behaviour:** adding exercises, calculating volume, finding personal bests
- **Edge cases:** empty workouts, bodyweight exercises, case-insensitive names, trimmed names
- **Error handling:** empty names, invalid sets/reps, negative weights, unknown exercises

GitHub Actions builds the project and runs every test on each push and pull request to `Development` and `main`.

## Branching Strategy

| Branch | Purpose |
|---|---|
| `main` | Production. Only updated by pull request from `Development`. |
| `Development` | Integration branch. Default branch; tested work is merged here before release. |
| `Feature` | Collects finished feature work before it goes into `Development`. |
| Short-lived branches (`Interface`) | One per issue, branched from `Feature` and merged back by pull request. |

### Workflow
```
Interface ->PR-> Feature ->PR-> Development ->PR-> main
```
1. Pick an issue from the project board and move it to **In Progress**.
2. Create a branch for the issue from `Feature`.
3. Commit small changes using Conventional Commits (`feat:`, `fix:`, `test:`, `docs:`, `ci:`, `build:`).
4. Open a pull request and link the issue (`Part of #<number>`).
5. CI must pass and the PR must be reviewed before merging.
6. `Feature` is merged into `Development` with `Closes #<number>`, which closes the issue.
7. At the end of a sprint, `Development` is merged into `main`.

### Branch Protection
`main` and `Development` are protected by a ruleset:
- No direct pushes. Pull requests are required.
- Force pushes and branch deletion are blocked.
- The CI status check must pass before merging.

## Project Management
Work is planned on the **GitHub Project board** using Agile practices:
- **User stories** for every issue, with acceptance criteria
- **Definition of Ready (DoR)** and **Definition of Done (DoD)** on every issue
- **Sprints** using the project's Iteration field
- **Milestones:** Setup & Backlog, Core Features & Testing, v1.0 Release
- **Labels** for type (`feature`, `bug`, `testing`, `docs`, `devops`) and priority

### Definition of Ready
- User story is clear and understood
- Acceptance criteria are written
- Dependencies identified
- Assigned to a sprint/milestone

### Definition of Done
- Code written on a feature branch
- Unit tests written and passing
- CI pipeline passes
- Pull request reviewed and merged into `Development`
- Documentation updated if needed
- All acceptance criteria met

## Contributing
See [CONTRIBUTING.md](CONTRIBUTING.md).

## Security
See [SECURITY.md](SECURITY.md) for how to report vulnerabilities.

## Licence
This project is licensed under the MIT Licence. See [LICENSE](LICENSE).
