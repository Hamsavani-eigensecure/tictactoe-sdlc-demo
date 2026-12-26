using System.Diagnostics.CodeAnalysis;

namespace TicTacToe;

public sealed class Game
{
    private const string RowDivider = "---+---+---";
    private const string Goodbye = "Thanks for playing. Goodbye!";

    private readonly TextReader _input;
    private readonly TextWriter _output;

    public Game(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public int Run()
    {
        while (PlayOneGame() && AskReplay())
        {
            // Every way out (q, n, end of input) ends with the same goodbye.
        }

        _output.WriteLine(Goodbye);
        return 0;
    }

    // Returns true when the game ends in a win or draw, false when the player quits.
    private bool PlayOneGame()
    {
        var board = new Board();
        var player = Player.X;
        WriteBoard(board);

        while (true)
        {
            var square = ReadMove(board, player);
            if (square is null)
            {
                return false;
            }

            board.TryPlace(square.Value, player);
            WriteBoard(board);

            if (board.Winner() is { } winner)
            {
                _output.WriteLine($"Player {winner} wins!");
                return true;
            }

            if (board.IsDraw())
            {
                _output.WriteLine("It's a draw!");
                return true;
            }

            player = Other(player);
        }
    }

    // Returns the chosen free square, or null when the player quits.
    private int? ReadMove(Board board, Player player)
    {
        while (true)
        {
            _output.Write($"Player {player}, choose a square (1-9) or q to quit: ");
            var entry = _input.ReadLine()?.Trim(' ');
            if (IsQuit(entry))
            {
                return null;
            }

            var error = ValidateMove(entry, board, out var square);
            if (error is null)
            {
                return square;
            }

            _output.WriteLine(error);
        }
    }

    // Returns true to play again, false to quit.
    private bool AskReplay()
    {
        while (true)
        {
            _output.Write("Play again? (y/n): ");
            var answer = _input.ReadLine()?.Trim(' ');
            if (IsQuit(answer) || answer is "n" or "N")
            {
                return false;
            }

            if (answer is "y" or "Y")
            {
                return true;
            }

            _output.WriteLine("Please type y or n.");
        }
    }

    // End of input counts as quitting (R18).
    private static bool IsQuit([NotNullWhen(false)] string? entry) => entry is null or "q" or "Q";

    // Checks the R13 table in order; returns the first matching message, or null if valid.
    private static string? ValidateMove(string entry, Board board, out int square)
    {
        square = 0;
        if (entry.Length == 0)
        {
            return "Nothing entered. Type a number from 1 to 9.";
        }

        // char.IsDigit would also accept non-ASCII digits, which the SPEC does not allow.
        if (!entry.All(c => c is >= '0' and <= '9'))
        {
            return "Invalid entry. Use digits only.";
        }

        if (entry.Length != 1 || entry == "0")
        {
            return "Out of range. Type a number from 1 to 9.";
        }

        square = entry[0] - '0';
        return board.IsFree(square) ? null : $"Square {square} is taken. Choose another.";
    }

    private void WriteBoard(Board board)
    {
        _output.WriteLine();
        _output.WriteLine(Row(board, 1));
        _output.WriteLine(RowDivider);
        _output.WriteLine(Row(board, 4));
        _output.WriteLine(RowDivider);
        _output.WriteLine(Row(board, 7));
        _output.WriteLine();
    }

    private static string Row(Board board, int firstSquare) =>
        $" {Cell(board, firstSquare)} | {Cell(board, firstSquare + 1)} | {Cell(board, firstSquare + 2)}";

    private static string Cell(Board board, int square) =>
        board.GetSquare(square)?.ToString() ?? square.ToString();

    private static Player Other(Player player) => player == Player.X ? Player.O : Player.X;
}
