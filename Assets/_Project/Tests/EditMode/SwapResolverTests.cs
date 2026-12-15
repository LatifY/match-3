using System.Collections.Generic;
using NUnit.Framework;
using Match3.Core;

public class SwapResolverTests
{
    static readonly string[] Rows =
    {
        "GBYPG",
        "YPGBY",
        "RRBGP",
        "PGRYB",
        "BYPGR"
    };

    static Board Build(params string[] rows)
    {
        int h = rows.Length;
        int w = rows[0].Length;
        Board board = new Board(w, h);
        for (int row = 0; row < h; row++)
        {
            int y = h - 1 - row;
            for (int x = 0; x < w; x++)
                board.SetCell(x, y, ToTile(rows[row][x]));
        }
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

    static TileType[] Snapshot(Board board)
    {
        TileType[] s = new TileType[board.Width * board.Height];
        for (int y = 0; y < board.Height; y++)
            for (int x = 0; x < board.Width; x++)
                s[y * board.Width + x] = board.GetCell(x, y);
        return s;
    }

    static SwapResolver Resolver(Board board)
    {
        return new SwapResolver(board, new MatchFinder(board));
    }

    [Test]
    public void StartBoard_HasNoMatches()
    {
        Board board = Build(Rows);
        Assert.AreEqual(0, new MatchFinder(board).FindMatches().Count);
    }

    [Test]
    public void SwapThatMakesMatch_ReturnsTrueAndSwaps()
    {
        Board board = Build(Rows);
        bool ok = Resolver(board).TrySwap(new Cell(2, 1), new Cell(2, 2), out List<Match> matches);

        Assert.IsTrue(ok);
        Assert.AreEqual(1, matches.Count);
        Assert.AreEqual(3, matches[0].Cells.Count);
        Assert.AreEqual(TileType.Red, board.GetCell(2, 2));
        Assert.AreEqual(TileType.Blue, board.GetCell(2, 1));
    }

    [Test]
    public void SwapOrderDoesNotMatter()
    {
        Board board = Build(Rows);
        bool ok = Resolver(board).TrySwap(new Cell(2, 2), new Cell(2, 1), out List<Match> matches);
        Assert.IsTrue(ok);
        Assert.AreEqual(1, matches.Count);
    }

    [Test]
    public void SwapWithoutMatch_ReturnsFalseAndBoardUnchanged()
    {
        Board board = Build(Rows);
        TileType[] before = Snapshot(board);

        bool ok = Resolver(board).TrySwap(new Cell(3, 0), new Cell(4, 0), out List<Match> matches);

        Assert.IsFalse(ok);
        Assert.IsNotNull(matches);
        Assert.AreEqual(0, matches.Count);
        CollectionAssert.AreEqual(before, Snapshot(board));
    }

    [TestCase(0, 0, 2, 0)]
    [TestCase(0, 0, 0, 2)]
    [TestCase(0, 0, 1, 1)]
    [TestCase(1, 1, 1, 1)]
    [TestCase(0, 0, 4, 4)]
    public void NotNeighbours_ReturnsFalseAndBoardUnchanged(int ax, int ay, int bx, int by)
    {
        Board board = Build(Rows);
        TileType[] before = Snapshot(board);

        bool ok = Resolver(board).TrySwap(new Cell(ax, ay), new Cell(bx, by), out List<Match> matches);

        Assert.IsFalse(ok);
        Assert.IsNotNull(matches);
        CollectionAssert.AreEqual(before, Snapshot(board));
    }

    [Test]
    public void SwapWithNone_ReturnsFalseAndBoardUnchanged()
    {
        Board board = Build(
            "GBYP.",
            "YPGBY",
            "RRBGP",
            "PGRYB",
            "BYPGR");
        TileType[] before = Snapshot(board);

        bool ok = Resolver(board).TrySwap(new Cell(3, 4), new Cell(4, 4), out List<Match> matches);

        Assert.IsFalse(ok);
        Assert.IsNotNull(matches);
        CollectionAssert.AreEqual(before, Snapshot(board));
    }
}