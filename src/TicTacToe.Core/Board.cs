namespace TicTacToe;

public enum Player
{
    X,
    O,
}

public sealed class Board
{
    private static readonly int[][] Lines =
    [
        [1, 2, 3], [4, 5, 6], [7, 8, 9],
        [1, 4, 7], [2, 5, 8], [3, 6, 9],
        [1, 5, 9], [3, 5, 7],
    ];

    private readonly Player?[] _squares = new Player?[9];

    public Player? GetSquare(int square) => _squares[square - 1];

    public bool IsFree(int square) => GetSquare(square) is null;

    public bool TryPlace(int square, Player player)
    {
        if (!IsFree(square))
        {
            return false;
        }

        _squares[square - 1] = player;
        return true;
    }

    public Player? Winner()
    {
        foreach (var line in Lines)
        {
            var first = GetSquare(line[0]);
            if (first is not null && first == GetSquare(line[1]) && first == GetSquare(line[2]))
            {
                return first;
            }
        }

        return null;
    }

    public bool IsFull() => _squares.All(square => square is not null);

    public bool IsDraw() => IsFull() && Winner() is null;
}
