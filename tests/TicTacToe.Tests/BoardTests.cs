namespace TicTacToe.Tests;

public class BoardTests
{
    public static TheoryData<int, int, int, Player> AllLinesForBothPlayers()
    {
        int[][] lines =
        [
            [1, 2, 3], [4, 5, 6], [7, 8, 9],
            [1, 4, 7], [2, 5, 8], [3, 6, 9],
            [1, 5, 9], [3, 5, 7],
        ];
        var data = new TheoryData<int, int, int, Player>();
        foreach (var player in new[] { Player.X, Player.O })
        {
            foreach (var line in lines)
            {
                data.Add(line[0], line[1], line[2], player);
            }
        }
        return data;
    }

    private static Board BoardWith(params (int Square, Player Player)[] moves)
    {
        var board = new Board();
        foreach (var (square, player) in moves)
        {
            Assert.True(board.TryPlace(square, player));
        }
        return board;
    }

    [Fact]
    public void R1_NewBoard_AllNineSquaresFree()
    {
        var board = new Board();

        for (var square = 1; square <= 9; square++)
        {
            Assert.True(board.IsFree(square));
            Assert.Null(board.GetSquare(square));
        }
        Assert.False(board.IsFull());
        Assert.Null(board.Winner());
    }

    [Fact]
    public void R1_Square1IsTopLeft_Square9IsBottomRight()
    {
        var top = BoardWith((1, Player.X), (2, Player.X), (3, Player.X));
        var bottom = BoardWith((7, Player.O), (8, Player.O), (9, Player.O));

        Assert.Equal(Player.X, top.Winner());
        Assert.Equal(Player.O, bottom.Winner());
    }

    [Theory]
    [MemberData(nameof(AllLinesForBothPlayers))]
    public void R4_FilledLine_IsWin(int a, int b, int c, Player player)
    {
        var board = BoardWith((a, player), (b, player), (c, player));

        Assert.Equal(player, board.Winner());
    }

    [Fact]
    public void R4_TwoInALine_IsNotWin()
    {
        var board = BoardWith((1, Player.X), (2, Player.X), (3, Player.O));

        Assert.Null(board.Winner());
    }

    [Fact]
    public void R5_FullBoardNoLine_IsDraw()
    {
        // X O X / X O O / O X X
        var board = BoardWith(
            (1, Player.X), (2, Player.O), (3, Player.X),
            (4, Player.X), (5, Player.O), (6, Player.O),
            (7, Player.O), (8, Player.X), (9, Player.X));

        Assert.True(board.IsFull());
        Assert.Null(board.Winner());
        Assert.True(board.IsDraw());
    }

    [Fact]
    public void R5_EightSquaresNoWinner_IsNotDraw()
    {
        // Square 9 is free, so it is not a draw yet (no early draw).
        var board = BoardWith(
            (1, Player.X), (2, Player.O), (3, Player.X),
            (4, Player.X), (5, Player.O), (6, Player.O),
            (7, Player.O), (8, Player.X));

        Assert.False(board.IsFull());
        Assert.False(board.IsDraw());
    }

    [Fact]
    public void R6_NinthMoveCompletingLine_IsWin()
    {
        // X O X / O O X / X X _  -> X plays 9, filling the board and completing 3-6-9.
        var board = BoardWith(
            (1, Player.X), (2, Player.O), (3, Player.X),
            (4, Player.O), (5, Player.O), (6, Player.X),
            (7, Player.X), (8, Player.X));

        Assert.True(board.TryPlace(9, Player.X));

        Assert.True(board.IsFull());
        Assert.Equal(Player.X, board.Winner());
        Assert.False(board.IsDraw());
    }

    [Fact]
    public void R12_TakenSquare_TryPlaceReturnsFalse_BoardUnchanged()
    {
        var board = BoardWith((5, Player.X));

        Assert.False(board.TryPlace(5, Player.O));
        Assert.Equal(Player.X, board.GetSquare(5));
    }
}
