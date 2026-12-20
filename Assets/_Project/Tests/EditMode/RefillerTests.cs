using System;
using System.Collections.Generic;
using NUnit.Framework;
using Match3.Core;

public class RefillerTests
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

    static void Dump(string title, Board board, List<TileSpawn> spawns)
    {
        TestContext.WriteLine(title);
        for (int y = board.Height - 1; y >= 0; y--)
        {
            char[] line = new char[board.Width];
            for (int x = 0; x < board.Width; x++)
                line[x] = ToChar(board.GetCell(x, y));
            TestContext.WriteLine(y + " " + new string(line));
        }
        if (spawns == null) return;
        TestContext.WriteLine("spawn sayisi: " + spawns.Count);
        foreach (TileSpawn s in spawns)
            TestContext.WriteLine("  (" + s.At.X + "," + s.At.Y + ") <- " + ToChar(s.Type));
    }

    [Test]
    public void FullBoard_NoSpawns()
    {
        Board board = Build("RGB", "BRG", "GBR");
        List<TileSpawn> spawns = new Refiller(new Random(1), 3).Fill(board);
        Dump("sonra", board, spawns);
        Assert.AreEqual(0, spawns.Count);
    }

    [Test]
    public void EmptyBoard_EverythingFilled()
    {
        Board board = new Board(4, 5);
        List<TileSpawn> spawns = new Refiller(new Random(1), 4).Fill(board);
        Dump("sonra", board, spawns);
        Assert.AreEqual(20, spawns.Count);
        for (int y = 0; y < 5; y++)
            for (int x = 0; x < 4; x++)
                Assert.AreNotEqual(TileType.None, board.GetCell(x, y));
    }

    [Test]
    public void ExistingTiles_AreNotChanged()
    {
        Board board = Build("...", "R..", "GBG", "BRY");
        Dump("once", board, null);
        List<TileSpawn> spawns = new Refiller(new Random(7), 5).Fill(board);
        Dump("sonra", board, spawns);
        Assert.AreEqual(5, spawns.Count);
        Assert.AreEqual(TileType.Red, board.GetCell(0, 2));
        Assert.AreEqual(TileType.Green, board.GetCell(0, 1));
        Assert.AreEqual(TileType.Blue, board.GetCell(1, 1));
        Assert.AreEqual(TileType.Green, board.GetCell(2, 1));
        Assert.AreEqual(TileType.Blue, board.GetCell(0, 0));
        Assert.AreEqual(TileType.Red, board.GetCell(1, 0));
        Assert.AreEqual(TileType.Yellow, board.GetCell(2, 0));
    }

    [Test]
    public void Spawns_MatchTheBoard()
    {
        Board board = Build("...", ".R.", "GBG");
        List<TileSpawn> spawns = new Refiller(new Random(3), 5).Fill(board);
        Dump("sonra", board, spawns);
        foreach (TileSpawn s in spawns)
            Assert.AreEqual(s.Type, board.GetCell(s.At.X, s.At.Y));
    }

    [Test]
    public void Colors_StayInRange()
    {
        Board board = new Board(8, 8);
        List<TileSpawn> spawns = new Refiller(new Random(42), 3).Fill(board);
        Dump("sonra", board, spawns);
        foreach (TileSpawn s in spawns)
        {
            Assert.AreNotEqual(TileType.None, s.Type);
            Assert.LessOrEqual((int)s.Type, 3);
        }
    }

    [Test]
    public void SameSeed_SameResult()
    {
        Board a = new Board(5, 5);
        Board b = new Board(5, 5);
        new Refiller(new Random(99), 5).Fill(a);
        new Refiller(new Random(99), 5).Fill(b);
        Dump("a", a, null);
        Dump("b", b, null);
        for (int y = 0; y < 5; y++)
            for (int x = 0; x < 5; x++)
                Assert.AreEqual(a.GetCell(x, y), b.GetCell(x, y));
    }
}