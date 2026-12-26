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
    public void R8_BoardShownAtStartAndAfterEveryValidMove()
    {
        var (output, _) = Play("1", "2", "3", "q");

        Assert.Equal(4, BoardCount(output));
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
}
