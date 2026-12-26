# CLAUDE.md: how to build Tic Tac Toe

Read `SPEC.md` first. It decides **what** the game does. If it is unclear or conflicts with a request, stop and ask.

## Tech stack

- C# on .NET 10 (`net10.0`), console app
- xUnit for tests
- No NuGet packages beyond those the `dotnet new xunit` template adds

If `dotnet --version` does not start with `10.`, stop and tell the user.

## Project layout

```text
TicTacToe.slnx
.gitignore
SPEC.md
CLAUDE.md
src/TicTacToe/
  Program.cs      connects Console.In and Console.Out to Game, returns the exit code
  Game.cs         turns, prompts, messages, replay, quit
  Board.cs        squares, moves, win and draw checks, no input or output
tests/TicTacToe.Tests/
  BoardTests.cs
  GameTests.cs
```

Add another file only when one of these gains a second clear job.

## Commands

Run from the repository root.

```bash
dotnet build                                  # must show 0 warnings
dotnet test                                   # all tests
dotnet test --filter "FullyQualifiedName~R4_" # tests for one rule
dotnet format --verify-no-changes             # style check
dotnet run --project src/TicTacToe            # play
```

## Coding rules

- `Game` takes a `TextReader` and a `TextWriter` in its constructor. Only `Program.cs` uses `Console`.
- `Game.Run()` returns the exit code, and `Program.cs` returns that value.
- Handle `ReadLine()` returning `null` (R18).
- Turn on `Nullable` and `TreatWarningsAsErrors` in both projects.
- Handle bad input with normal checks, not exceptions.
- Keep methods short with clear names. Comment only to explain why.
- No interfaces, dependency injection or design patterns unless a rule needs them.

## Testing rules

- Every rule has at least one test, and its name starts with the rule number: `R6_NinthMoveCompletingLine_IsWin`.
- Write the test first and see it fail, then write the code.
- Test messages and prompts by running `Game` with a `StringReader` and `StringWriter`, and compare the exact text from `SPEC.md`. Treat `\r\n` and `\n` as equal.
- R4 tests all 8 lines for both X and O. R13 tests every example in its table.
- Tests must not need a keyboard, the network, files or a delay.

## Git rules

- If there is no repository, run `git init -b main`, then commit only `SPEC.md`, `CLAUDE.md` and `.gitignore` (`dotnet new gitignore`) to `main`. This is the only direct commit to `main`.
- Do all other work on a branch such as `feature/game`.
- Before every commit, `dotnet build`, `dotnet test` and `dotnet format --verify-no-changes` must pass.
- Make small commits, one rule or a few related rules each, with the rule numbers in the message: `R4-R6: detect wins and draws`. Commit the test and its code together.
- Ask the user before pushing or merging into `main`.

## Never

- Never push, merge into `main`, force-push or rewrite history without the user's approval.
- Never commit with a failing build or test.
- Never delete, skip or weaken a test to make it pass.
- Never change `SPEC.md` or build anything it lists as out of scope without the user's approval.
- Never add a database, file reading or writing, network calls or a UI framework to the game.
- Never add a NuGet package without asking.
- Never say a rule is done without running its tests.
