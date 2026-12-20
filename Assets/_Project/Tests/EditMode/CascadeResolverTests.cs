using System;
using System.Collections.Generic;
using NUnit.Framework;
using Match3.Core;

public class CascadeResolverTests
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

    static void DumpBoard(string title, Board board)
    {
        TestContext.WriteLine(title);
        for (int y = board.Height - 1; y >= 0; y--)
        {
            char[] line = new char[board.Width];
            for (int x = 0; x < board.Width; x++)
                line[x] = ToChar(board.GetCell(x, y));
            TestContext.WriteLine(y + " " + new string(line));
        }
    }

    static void DumpSteps(List<CascadeStep> steps)
    {
        TestContext.WriteLine("tur sayisi: " + steps.Count);
        for (int i = 0; i < steps.Count; i++)
        {
            CascadeStep s = steps[i];
            TestContext.WriteLine("--- tur " + (i + 1) + " ---");
            foreach (Match m in s.Matches)
            {
                string cells = "";
                foreach (Cell c in m.Cells) cells += "(" + c.X + "," + c.Y + ") ";
                TestContext.WriteLine("  match: " + cells);
            }
            foreach (TileMove mv in s.Moves)
                TestContext.WriteLine("  move: (" + mv.From.X + "," + mv.From.Y + ") -> (" + mv.To.X + "," + mv.To.Y + ")");
            foreach (TileSpawn sp in s.Spawns)
                TestContext.WriteLine("  spawn: (" + sp.At.X + "," + sp.At.Y + ") <- " + ToChar(sp.Type));
        }
    }

    static CascadeResolver Make(Board board, int seed)
    {
        return new CascadeResolver(board, new MatchFinder(board), new Gravity(), new Refiller(new Random(seed), 5));
    }

    static bool Contains(Match m, int x, int y)
    {
        foreach (Cell c in m.Cells)
            if (c.X == x && c.Y == y) return true;
        return false;
    }

    static void AssertStable(Board board)
    {
        for (int y = 0; y < board.Height; y++)
            for (int x = 0; x < board.Width; x++)
                Assert.AreNotEqual(TileType.None, board.GetCell(x, y), "bos hucre: (" + x + "," + y + ")");
        Assert.AreEqual(0, new MatchFinder(board).FindMatches().Count, "resolve sonrasi hala match var");
    }

    [Test]
    public void NoMatch_NoSteps()
    {
        Board board = Build("RGB", "BRG", "GBR");
        List<CascadeStep> steps = Make(board, 1).Resolve();
        DumpSteps(steps);
        DumpBoard("sonra", board);
        Assert.AreEqual(0, steps.Count);
        Assert.AreEqual(TileType.Red, board.GetCell(0, 2));
        Assert.AreEqual(TileType.Red, board.GetCell(2, 0));
    }

    [Test]
    public void SingleMatch_FirstStepIsCorrect()
    {
        Board board = Build("GBY", "BYG", "RRR");
        DumpBoard("once", board);
        List<CascadeStep> steps = Make(board, 3).Resolve();
        DumpSteps(steps);
        DumpBoard("sonra", board);
        Assert.GreaterOrEqual(steps.Count, 1);
        Assert.AreEqual(1, steps[0].Matches.Count);
        Assert.AreEqual(3, steps[0].Matches[0].Cells.Count);
        Assert.AreEqual(6, steps[0].Moves.Count);
        Assert.AreEqual(3, steps[0].Spawns.Count);
    }

    [Test]
    public void FallingTile_CreatesCascade()
    {
        Board board = Build("BYG", "RGY", "RYG", "RBB");
        DumpBoard("once", board);
        List<CascadeStep> steps = Make(board, 5).Resolve();
        DumpSteps(steps);
        DumpBoard("sonra", board);
        Assert.GreaterOrEqual(steps.Count, 2);
        Assert.AreEqual(1, steps[0].Moves.Count);
        Assert.AreEqual(new Cell(0, 3), steps[0].Moves[0].From);
        Assert.AreEqual(new Cell(0, 0), steps[0].Moves[0].To);
        Assert.AreEqual(3, steps[0].Spawns.Count);
        bool found = false;
        foreach (Match m in steps[1].Matches)
            if (Contains(m, 0, 0) && Contains(m, 1, 0) && Contains(m, 2, 0)) found = true;
        Assert.IsTrue(found, "2. turda alt satir BBB bulunmali");
    }

    [Test]
    public void TwoMatches_ClearedInSameStep()
    {
        Board board = Build("GYB", "RRR", "YGB", "BBB");
        DumpBoard("once", board);
        List<CascadeStep> steps = Make(board, 8).Resolve();
        DumpSteps(steps);
        DumpBoard("sonra", board);
        Assert.AreEqual(2, steps[0].Matches.Count);
        Assert.AreEqual(6, steps[0].Spawns.Count);
    }

    [Test]
    public void AfterResolve_BoardIsFullAndStable()
    {
        for (int seed = 0; seed < 20; seed++)
        {
            Board board = Build("RGBY", "RBYG", "RYGB", "GGGP");
            List<CascadeStep> steps = Make(board, seed).Resolve();
            TestContext.WriteLine("seed " + seed + ": " + steps.Count + " tur");
            AssertStable(board);
        }
    }

    [Test]
    public void Steps_CountMatchesInLog()
    {
        Board board = Build("BYG", "RGY", "RYG", "RBB");
        List<CascadeStep> steps = Make(board, 5).Resolve();
        DumpSteps(steps);
        foreach (CascadeStep s in steps)
        {
            Assert.Greater(s.Matches.Count, 0);
            int cleared = 0;
            foreach (Match m in s.Matches) cleared += m.Cells.Count;
            Assert.GreaterOrEqual(s.Spawns.Count, 1);
            Assert.LessOrEqual(s.Spawns.Count, cleared);
        }
    }
}