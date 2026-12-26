namespace TicTacToe.Tests;

// Game output has no echo of what the player typed (that comes from the console),
// so in expected text a prompt is followed directly by whatever Game writes next.
public class GameTests
{
    private const string EmptyBoard =
        "\n 1 | 2 | 3\n---+---+---\n 4 | 5 | 6\n---+---+---\n 7 | 8 | 9\n\n";

    private const string BoardAfterX5 =
        "\n 1 | 2 | 3\n---+---+---\n 4 | X | 6\n---+---+---\n 7 | 8 | 9\n\n";

    private const string BoardAfterX5O1 =
        "\n O | 2 | 3\n---+---+---\n 4 | X | 6\n---+---+---\n 7 | 8 | 9\n\n";

    private const string PromptX = "Player X, choose a square (1-9) or q to quit: ";
    private const string PromptO = "Player O, choose a square (1-9) or q to quit: ";

    private const string NothingEntered = "Nothing entered. Type a number from 1 to 9.";
    private const string DigitsOnly = "Invalid entry. Use digits only.";
    private const string OutOfRange = "Out of range. Type a number from 1 to 9.";

    private const string Goodbye = "Thanks for playing. Goodbye!\n";
    private const string ReplayPrompt = "Play again? (y/n): ";
    private const string PleaseTypeYOrN = "Please type y or n.\n";

    private const string XWins = "Player X wins!";
    private const string OWins = "Player O wins!";
    private const string Draw = "It's a draw!";

    // X takes 1-2-3 on its third move.
    private static readonly string[] XWinMoves = ["1", "4", "2", "5", "3"];

    // O takes 4-5-6 on its third move.
    private static readonly string[] OWinMoves = ["1", "4", "2", "5", "9", "6"];

    // Ends X O X / X O O / O X X with no line.
    private static readonly string[] DrawMoves = ["1", "2", "3", "5", "4", "6", "8", "7", "9"];

    // Ends X O X / O X O / O X X; X's 9th-square move completes 1-5-9.
    private static readonly string[] NinthMoveWinMoves = ["1", "2", "3", "4", "5", "6", "8", "7", "9"];

    private static string BoardText(string row1, string row2, string row3) =>
        $"\n {row1}\n---+---+---\n {row2}\n---+---+---\n {row3}\n\n";

    private static string[] Then(string[] moves, params string[] more) => [.. moves, .. more];

    private static string After(string output, string marker) =>
        output[(output.IndexOf(marker, StringComparison.Ordinal) + marker.Length)..];

    private static (string Output, int ExitCode) Play(params string[] lines)
    {
        var input = new StringReader(string.Join("\n", lines));
        var output = new StringWriter();
        var exitCode = new Game(input, output).Run();
        return (output.ToString().Replace("\r\n", "\n"), exitCode);
    }

    private static int CountOf(string text, string part)
    {
        var count = 0;
        for (var i = text.IndexOf(part, StringComparison.Ordinal); i >= 0; i = text.IndexOf(part, i + 1, StringComparison.Ordinal))
        {
            count++;
        }
        return count;
    }

    private static int BoardCount(string output) => CountOf(output, "---+---+---") / 2;

    [Fact]
    public void R1_NewGame_ShowsEmptyNumberedBoard()
    {
        var (output, _) = Play("q");

        Assert.StartsWith(EmptyBoard, output);
    }

    [Fact]
    public void R2_FirstPrompt_IsPlayerX()
    {
        var (output, _) = Play("q");

        Assert.StartsWith(EmptyBoard + PromptX, output);
    }

    [Fact]
    public void R2_ReplayAfterOWins_StartsWithPlayerX()
    {
        var (output, _) = Play(Then(OWinMoves, "y", "q"));

        Assert.EndsWith(OWins + "\n" + ReplayPrompt + EmptyBoard + PromptX + Goodbye, output);
    }

    [Fact]
    public void R3_ValidMove_PassesTurnToO()
    {
        var (output, _) = Play("5", "q");

        Assert.StartsWith(EmptyBoard + PromptX + BoardAfterX5 + PromptO, output);
    }

    [Fact]
    public void R3_SecondMove_PassesTurnBackToX()
    {
        var (output, _) = Play("5", "1", "q");

        Assert.StartsWith(
            EmptyBoard + PromptX + BoardAfterX5 + PromptO + BoardAfterX5O1 + PromptX,
            output);
    }

    [Fact]
    public void R4_XCompletesLine_ShowsPlayerXWins()
    {
        var (output, _) = Play(Then(XWinMoves, "n"));

        Assert.Contains(XWins, output);
        Assert.DoesNotContain(OWins, output);
    }

    [Fact]
    public void R4_OCompletesLine_ShowsPlayerOWins()
    {
        var (output, _) = Play(Then(OWinMoves, "n"));

        Assert.Contains(OWins, output);
        Assert.DoesNotContain(XWins, output);
    }

    [Fact]
    public void R4_XFillsDiagonal_1_5_9_Wins()
    {
        var (output, _) = Play("1", "2", "5", "3", "9", "n");

        Assert.Contains(BoardText("X | O | O", "4 | X | 6", "7 | 8 | X") + XWins + "\n", output);
    }

    [Fact]
    public void R4_XFillsDiagonal_3_5_7_Wins()
    {
        var (output, _) = Play("3", "1", "5", "2", "7", "n");

        Assert.Contains(BoardText("O | O | X", "4 | X | 6", "X | 8 | 9") + XWins + "\n", output);
    }

    [Fact]
    public void R4_OFillsDiagonal_1_5_9_Wins()
    {
        var (output, _) = Play("2", "1", "3", "5", "7", "9", "n");

        Assert.Contains(BoardText("O | X | X", "4 | O | 6", "X | 8 | O") + OWins + "\n", output);
        Assert.DoesNotContain(XWins, output);
    }

    [Fact]
    public void R4_OFillsDiagonal_3_5_7_Wins()
    {
        var (output, _) = Play("1", "3", "2", "5", "9", "7", "n");

        Assert.Contains(BoardText("X | X | O", "4 | O | 6", "O | 8 | X") + OWins + "\n", output);
        Assert.DoesNotContain(XWins, output);
    }

    [Fact]
    public void R5_FullBoardNoWinner_ShowsDraw()
    {
        var (output, _) = Play(Then(DrawMoves, "n"));

        Assert.Contains(Draw, output);
        Assert.DoesNotContain("wins!", output);
    }

    [Fact]
    public void R6_NinthMoveCompletesLine_ShowsWinNotDraw()
    {
        var (output, _) = Play(Then(NinthMoveWinMoves, "n"));

        Assert.Contains(XWins, output);
        Assert.DoesNotContain(Draw, output);
    }

    [Fact]
    public void R7_AfterWin_NoMoreMovePrompts()
    {
        var (output, _) = Play(Then(XWinMoves, "6", "7", "n"));

        Assert.Equal(5, CountOf(output, "choose a square"));
        Assert.DoesNotContain("choose a square", After(output, XWins));
    }

    [Fact]
    public void R7_AfterDraw_NoMoreMovePrompts()
    {
        var (output, _) = Play(Then(DrawMoves, "1", "n"));

        Assert.Equal(9, CountOf(output, "choose a square"));
        Assert.DoesNotContain("choose a square", After(output, Draw));
    }

    [Fact]
    public void R8_FinalMove_BoardShownBeforeResult()
    {
        var (output, _) = Play(Then(XWinMoves, "n"));

        Assert.Equal(6, BoardCount(output));
        Assert.Contains(BoardText("X | X | X", "O | O | 6", "7 | 8 | 9") + XWins, output);
    }

    [Fact]
    public void R8_BoardShownAtStartAndAfterEveryValidMove()
    {
        var (output, _) = Play("1", "2", "3", "q");

        Assert.Equal(4, BoardCount(output));
    }

    [Fact]
    public void R8_InvalidEntry_BoardNotShownAgain()
    {
        var (output, _) = Play("x", "5", "5", "q");

        Assert.Equal(2, BoardCount(output));
    }

    [Fact]
    public void R9_TakenSquaresShowMark_FreeShowNumber()
    {
        var (output, _) = Play("5", "1", "q");

        Assert.Contains(BoardAfterX5O1, output);
    }

    [Fact]
    public void R9_Board_HasBlankLineBeforeAndAfter_NoTrailingSpaces()
    {
        var (output, _) = Play("q");

        var lines = EmptyBoard.Split('\n');
        Assert.Equal("", lines[0]);
        Assert.Equal("", lines[6]);
        Assert.All(lines, line => Assert.False(line.EndsWith(' ')));
        Assert.StartsWith(EmptyBoard, output);
    }

    [Fact]
    public void R10_MovePrompt_ExactTextNamesCurrentPlayer_EndsWithSpace()
    {
        var (output, _) = Play("5", "q");

        Assert.Contains(BoardAfterX5 + PromptO, output);
        Assert.EndsWith(": ", PromptO);
    }

    [Fact]
    public void R11_Win_MessageFollowsFinalBoard()
    {
        var (output, _) = Play(Then(OWinMoves, "n"));

        Assert.Contains(BoardText("X | X | 3", "O | O | O", "7 | 8 | X") + OWins + "\n", output);
    }

    [Fact]
    public void R11_Draw_MessageFollowsFinalBoard()
    {
        var (output, _) = Play(Then(DrawMoves, "n"));

        Assert.Contains(BoardText("X | O | X", "X | O | O", "O | X | X") + Draw + "\n", output);
    }

    [Fact]
    public void R12_SpacesAroundMove_Accepted()
    {
        var (output, _) = Play("  5  ", "q");

        Assert.StartsWith(EmptyBoard + PromptX + BoardAfterX5 + PromptO, output);
    }

    [Theory]
    [InlineData("", NothingEntered)]
    [InlineData("   ", NothingEntered)]
    [InlineData("abc", DigitsOnly)]
    [InlineData("-1", DigitsOnly)]
    [InlineData("2.5", DigitsOnly)]
    [InlineData("1 2", DigitsOnly)]
    [InlineData("\t", DigitsOnly)]
    [InlineData("0", OutOfRange)]
    [InlineData("10", OutOfRange)]
    [InlineData("05", OutOfRange)]
    public void R13_InvalidEntry_ShowsMessage(string entry, string message)
    {
        var (output, _) = Play(entry, "q");

        Assert.StartsWith(EmptyBoard + PromptX + message + "\n" + PromptX, output);
    }

    [Fact]
    public void R13_TakenSquare_ShowsMessage()
    {
        var (output, _) = Play("5", "5", "q");

        Assert.Contains(BoardAfterX5 + PromptO + "Square 5 is taken. Choose another.\n" + PromptO, output);
    }

    [Fact]
    public void R13_InvalidEntry_ShowsExactlyOneMessage()
    {
        var (output, _) = Play("1 2", "q");

        Assert.Equal(1, CountOf(output, DigitsOnly));
        Assert.DoesNotContain(OutOfRange, output);
        Assert.DoesNotContain(NothingEntered, output);
    }

    [Fact]
    public void R13_InvalidEntry_SamePlayerAskedAgain_BoardUnchanged()
    {
        var (output, _) = Play("5", "5", "1", "q");

        Assert.Contains(
            PromptO + "Square 5 is taken. Choose another.\n" + PromptO + BoardAfterX5O1 + PromptX,
            output);
    }

    [Fact]
    public void R13_ManyInvalidEntries_ThenValid_Accepted()
    {
        var (output, _) = Play("a", "", "0", "99", "x1", "5", "q");

        Assert.Equal(6, CountOf(output, PromptX));
        Assert.Contains(BoardAfterX5 + PromptO, output);
    }

    [Theory]
    [InlineData("q")]
    [InlineData("Q")]
    [InlineData(" q ")]
    public void R14_QuitAtMovePrompt_SaysGoodbye(string entry)
    {
        var (output, _) = Play(entry);

        Assert.Equal(EmptyBoard + PromptX + Goodbye, output);
    }

    [Fact]
    public void R14_QuitMidGame_NoWinnerDeclared()
    {
        var (output, _) = Play("1", "4", "2", "q");

        Assert.EndsWith(PromptO + Goodbye, output);
        Assert.DoesNotContain("wins!", output);
        Assert.DoesNotContain(Draw, output);
    }

    [Theory]
    [InlineData("q")]
    [InlineData("Q")]
    public void R14_QuitAtReplayPrompt_SaysGoodbye(string answer)
    {
        var (output, _) = Play(Then(XWinMoves, answer));

        Assert.EndsWith(XWins + "\n" + ReplayPrompt + Goodbye, output);
    }

    [Fact]
    public void R15_AfterWin_ShowsReplayPrompt()
    {
        var (output, _) = Play(Then(XWinMoves, "n"));

        Assert.EndsWith(XWins + "\n" + ReplayPrompt + Goodbye, output);
    }

    [Fact]
    public void R15_AfterDraw_ShowsReplayPrompt()
    {
        var (output, _) = Play(Then(DrawMoves, "n"));

        Assert.EndsWith(Draw + "\n" + ReplayPrompt + Goodbye, output);
    }

    [Theory]
    [InlineData("y")]
    [InlineData("Y")]
    [InlineData(" y ")]
    public void R16_Yes_StartsNewGame(string answer)
    {
        var (output, _) = Play(Then(XWinMoves, answer, "q"));

        Assert.EndsWith(ReplayPrompt + EmptyBoard + PromptX + Goodbye, output);
        Assert.Equal(7, BoardCount(output));
    }

    [Theory]
    [InlineData("n")]
    [InlineData("N")]
    [InlineData(" N ")]
    public void R16_No_SaysGoodbyeAndEnds(string answer)
    {
        var (output, _) = Play(Then(XWinMoves, answer, "5"));

        Assert.EndsWith(XWins + "\n" + ReplayPrompt + Goodbye, output);
        Assert.Equal(6, BoardCount(output));
    }

    [Theory]
    [InlineData("maybe")]
    [InlineData("")]
    [InlineData("yes")]
    [InlineData("5")]
    public void R17_OtherAnswer_ShowsPleaseTypeYOrN_AndAsksAgain(string answer)
    {
        var (output, _) = Play(Then(XWinMoves, answer, "n"));

        Assert.EndsWith(ReplayPrompt + PleaseTypeYOrN + ReplayPrompt + Goodbye, output);
    }

    [Fact]
    public void R18_EndOfInputAtReplayPrompt_SaysGoodbye()
    {
        var (output, _) = Play(XWinMoves);

        Assert.EndsWith(XWins + "\n" + ReplayPrompt + Goodbye, output);
    }

    [Fact]
    public void R19_AnswerNo_ReturnsZero()
    {
        var (_, exitCode) = Play(Then(DrawMoves, "n"));

        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void R18_EndOfInputAtFirstPrompt_SaysGoodbye()
    {
        var (output, _) = Play();

        Assert.Equal(EmptyBoard + PromptX + Goodbye, output);
    }

    [Fact]
    public void R18_EndOfInputAtMovePrompt_SaysGoodbye()
    {
        var (output, _) = Play("5");

        Assert.Equal(EmptyBoard + PromptX + BoardAfterX5 + PromptO + Goodbye, output);
    }

    [Fact]
    public void R18_EndOfInputAfterInvalidEntry_SaysGoodbye()
    {
        var (output, _) = Play("abc");

        Assert.EndsWith(DigitsOnly + "\n" + PromptX + Goodbye, output);
    }

    [Fact]
    public void R19_Quit_ReturnsZero()
    {
        var (_, exitCode) = Play("5", "q");

        Assert.Equal(0, exitCode);
    }

    [Fact]
    public void R19_EndOfInput_ReturnsZero()
    {
        var (_, exitCode) = Play("5");

        Assert.Equal(0, exitCode);
    }
}
