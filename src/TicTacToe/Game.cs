namespace TicTacToe;

public sealed class Game
{
    private const string RowDivider = "---+---+---";

    private readonly TextReader _input;
    private readonly TextWriter _output;

    public Game(TextReader input, TextWriter output)
    {
        _input = input;
        _output = output;
    }

    public int Run()
    {
        PlayOneGame();
        return 0;
    }

    private void PlayOneGame()
    {
        var board = new Board();
        var player = Player.X;
        WriteBoard(board);

        while (true)
        {
            var square = ReadMove(player);
            if (square is null)
            {
                return;
            }

            board.TryPlace(square.Value, player);
            WriteBoard(board);
            player = Other(player);
        }
    }

    // Returns the chosen square, or null when the player quits.
    private int? ReadMove(Player player)
    {
        _output.Write($"Player {player}, choose a square (1-9) or q to quit: ");
        var entry = _input.ReadLine();
        if (entry is null || entry == "q")
        {
            return null;
        }

        return entry[0] - '0';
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
