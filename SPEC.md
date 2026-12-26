# SPEC: Tic Tac Toe (C# console)

Two people play tic tac toe at one keyboard, taking turns in a console window.
This file says **what** to build. `CLAUDE.md` says how.

## Rules

Each rule must be proven by at least one automated test.

### Game

- **R1** A new game has an empty 3x3 board. Squares are numbered 1 to 9, left to right, top to bottom.
- **R2** X makes the first move of every game, including replays.
- **R3** After a valid move that does not end the game, the turn passes to the other player.
- **R4** A player wins by filling any of the 8 lines: 1-2-3, 4-5-6, 7-8-9, 1-4-7, 2-5-8, 3-6-9, 1-5-9, 3-5-7.
- **R5** The game is a draw when all 9 squares are filled and nobody has won. A draw is not declared earlier.
- **R6** A 9th move that completes a line is a win, not a draw.
- **R7** The game ends at once on a win or a draw. No more moves are requested.

### Display

- **R8** The board is shown at the start of each game and after every valid move, including the last. It is not shown again after an invalid entry.
- **R9** A free square shows its number. A taken square shows `X` or `O`.
- **R10** Each turn shows the move prompt, naming the current player.
- **R11** A finished game shows the win message or the draw message, after the final board.

### Move input

- **R12** Leading and trailing spaces are ignored. The remaining text is a valid move only if it is a single digit from 1 to 9 and that square is free.
- **R13** An invalid entry shows exactly one error message, chosen by the first match below. The board and the turn do not change, and the same player is asked again. Tries are unlimited.

| Order | Entry | Examples | Message |
|---|---|---|---|
| 1 | Empty or only spaces | Enter key | `Nothing entered. Type a number from 1 to 9.` |
| 2 | Any character other than 0-9 | `abc`, `-1`, `2.5`, `1 2` | `Invalid entry. Use digits only.` |
| 3 | Digits, but not exactly 1 to 9 | `0`, `10`, `05` | `Out of range. Type a number from 1 to 9.` |
| 4 | Square already taken | `5` when 5 is taken | `Square 5 is taken. Choose another.` |

`q` and `Q` are handled by R14 before this table is applied.

### Quit and replay

- **R14** `q` or `Q` at any prompt shows the goodbye message and ends the program. No winner is declared for an unfinished game.
- **R15** After a win or a draw, the replay prompt is shown.
- **R16** At the replay prompt, `y` or `Y` starts a new game. `n` or `N` shows the goodbye message and ends the program. Spaces around the answer are ignored.
- **R17** Any other answer at the replay prompt shows `Please type y or n.` and asks again.
- **R18** If the input stream ends (for example Ctrl+Z then Enter on Windows), the program behaves as if `q` was entered. It does not crash.
- **R19** Every normal ending returns exit code 0.

## Console behaviour

Message text must match exactly. Prompts end with one space, and the player types on the same line.

| Item | Text |
|---|---|
| Move prompt | `Player X, choose a square (1-9) or q to quit: ` |
| Win | `Player X wins!` |
| Draw | `It's a draw!` |
| Replay prompt | `Play again? (y/n): ` |
| Goodbye | `Thanks for playing. Goodbye!` |

`X` becomes `O` when it is O's turn or O wins.

The board has one blank line before it and one after it, with no trailing spaces on any line. The console is never cleared. Example:

```text

 1 | 2 | 3
---+---+---
 4 | 5 | 6
---+---+---
 7 | 8 | 9

Player X, choose a square (1-9) or q to quit: 5

 1 | 2 | 3
---+---+---
 4 | X | 6
---+---+---
 7 | 8 | 9

Player O, choose a square (1-9) or q to quit: 5
Square 5 is taken. Choose another.
Player O, choose a square (1-9) or q to quit: q
Thanks for playing. Goodbye!
```

## Out of scope

- Computer opponent, online or network play
- Scores, statistics, player names, choice of who starts
- Undo, hints, timers, early draw detection
- Other board sizes or win rules
- Database, saved games, settings files, log files
- Any UI framework, colours, sound, mouse or arrow-key input
- Languages other than English

## Done when

R1 to R19 each have a passing test, the build has no warnings, and a person has played one win, one draw and one quit by hand.
