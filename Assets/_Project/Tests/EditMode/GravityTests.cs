using System.Collections.Generic;
using NUnit.Framework;
using Match3.Core;

public class GravityTests
{
    static Board Build(params string[] rows)
    {
        int h = rows.Length, w = rows[0].Length;
        Board board = new Board(w, h);
        for (int row = 0; row < h; row++)
            for (int x = 0; x < w; x++)
                board.SetCell(x, h - 1 - row, ToTile(rows[row][x]));
        return board;
    }

    static TileType ToTile(char c)
    {
        switch (c)
        {
            case 'R': return TileType.Red;
            case 'G': return TileType.Green;
            case 'B': return TileType.Blue;
            case 'Y': return TileType.Yellow;
            case 'P': return TileType.Pink;
            default: return TileType.None;
        }
    }

    static char ToChar(TileType t)
    {
        switch (t)
        {
            case TileType.Red: return 'R';
            case TileType.Green: return 'G';
            case TileType.Blue: return 'B';
            case TileType.Yellow: return 'Y';
            case TileType.Pink: return 'P';
            default: return '.';
        }
    }

    static string[] Rows(Board board)
    {
        string[] rows = new string[board.Height];
        for (int row = 0; row < board.Height; row++)
        {
            char[] line = new char[board.Width];
            for (int x = 0; x < board.Width; x++)
                line[x] = ToChar(board.GetCell(x, board.Height - 1 - row));
            rows[row] = new string(line);
        }
        return rows;
    }

    static void AssertBoard(Board board, params string[] expected)
    {
        string[] actual = Rows(board);
        TestContext.WriteLine("beklenen:\n" + string.Join("\n", expected));
        TestContext.WriteLine("gelen:\n" + string.Join("\n", actual));
        CollectionAssert.AreEqual(expected, actual);
    }

    [Test]
    public void FullBoard_NothingMoves()
    {
        Board board = Build("RGB", "GBR", "BRG");
        List<TileMove> moves = new Gravity().Apply(board);
        Assert.AreEqual(0, moves.Count);
        AssertBoard(board, "RGB", "GBR", "BRG");
    }

    [Test]
    public void EmptyBoard_NothingMoves()
    {
        Board board = Build("...", "...", "...");
        List<TileMove> moves = new Gravity().Apply(board);
        Assert.AreEqual(0, moves.Count);
        AssertBoard(board, "...", "...", "...");
    }

    [Test]
    public void SingleTileAtTop_FallsToBottom()
    {
        Board board = Build("R", ".", ".", ".");
        List<TileMove> moves = new Gravity().Apply(board);
        AssertBoard(board, ".", ".", ".", "R");
        Assert.AreEqual(1, moves.Count);
        Assert.AreEqual(new Cell(0, 3), moves[0].From);
        Assert.AreEqual(new Cell(0, 0), moves[0].To);
    }

    [Test]
    public void TilesKeepTheirOrder()
    {
        Board board = Build("R", ".", "G", ".", "B", ".");
        new Gravity().Apply(board);
        AssertBoard(board, ".", ".", ".", "R", "G", "B");
    }

    [Test]
    public void MixedColumns_FallCorrectly()
    {
        Board board = Build(
            "R.G",
            ".B.",
            "G..",
            "BRY");
        List<TileMove> moves = new Gravity().Apply(board);
        AssertBoard(board,
            "...",
            "R..",
            "GBG",
            "BRY");
        Assert.AreEqual(3, moves.Count);
    }

    [Test]
    public void BottomTilesThatDoNotMove_AreNotReported()
    {
        Board board = Build("R", ".", "G", "B");
        List<TileMove> moves = new Gravity().Apply(board);
        Assert.AreEqual(1, moves.Count);
        Assert.AreEqual(new Cell(0, 3), moves[0].From);
        Assert.AreEqual(new Cell(0, 2), moves[0].To);
    }
}