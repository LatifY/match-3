using System.Collections.Generic;
using NUnit.Framework;
using Match3.Core;

public class MatchFinderTests
{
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

    static List<Match> Find(params string[] rows)
    {
        Board board = Build(rows);
        List<Match> matches = new MatchFinder(board).FindMatches();
        Dump(board, matches);
        return matches;
    }

    static void Dump(Board board, List<Match> matches)
    {
        var sb = new System.Text.StringBuilder();
        int w = board.Width;
        string pad = new string(' ', w * 2);
        sb.AppendLine("    " + "BOARD".PadRight(w * 2) + "   " + "MATCH");
        for (int y = board.Height - 1; y >= 0; y--)
        {
            sb.Append(y.ToString().PadLeft(2)).Append(" |");
            for (int x = 0; x < w; x++) sb.Append(' ').Append(ToChar(board.GetCell(x, y)));
            sb.Append("  |");
            for (int x = 0; x < w; x++) sb.Append(' ').Append(MatchIndexAt(matches, x, y));
            sb.AppendLine();
        }
        sb.Append("    ");
        for (int x = 0; x < w; x++) sb.Append(' ').Append(x % 10);
        sb.Append("   ");
        for (int x = 0; x < w; x++) sb.Append(' ').Append(x % 10);
        sb.AppendLine();
        sb.AppendLine();
        if (matches == null) { sb.AppendLine("matches = null"); TestContext.WriteLine(sb.ToString()); return; }
        sb.AppendLine("Toplam match: " + matches.Count);
        for (int i = 0; i < matches.Count; i++)
        {
            Match m = matches[i];
            sb.AppendLine();
            sb.AppendLine("[" + i + "]  hucre: " + m.Cells.Count + "   en uzun: " + m.LongestRun + "   L/T: " + (m.IsLOrT ? "evet" : "hayir"));
            foreach (Run r in m.Runs)
                sb.AppendLine("     run  " + (r.isHorizontal ? "yatay" : "dikey") + "  bas=(" + r.startX + "," + r.startY + ")  uzunluk=" + r.length);
            sb.Append("     hucreler:");
            foreach (Cell c in m.Cells) sb.Append(" (" + c.X + "," + c.Y + ")");
            sb.AppendLine();
        }
        TestContext.WriteLine(sb.ToString());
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

    static char MatchIndexAt(List<Match> matches, int x, int y)
    {
        if (matches == null) return '.';
        for (int i = 0; i < matches.Count; i++)
            foreach (Cell c in matches[i].Cells)
                if (c.X == x && c.Y == y) return (char)('0' + i % 10);
        return '.';
    }

    [Test]
    public void EmptyBoard_NoMatches()
    {
        var m = Find(
            "......",
            "......",
            "......",
            "......",
            "......",
            "......",
            "......");
        Assert.AreEqual(0, m.Count);
    }

    [Test]
    public void TwoInARow_NoMatches()
    {
        var m = Find(
            "RRGBYP",
            "GBYPRG",
            "BYPRGB",
            "YPRGBY",
            "PRGBYP",
            "RGBYPR",
            "GBYPRG");
        Assert.AreEqual(0, m.Count);
    }

    [Test]
    public void Horizontal3_Middle()
    {
        var m = Find(
            "......",
            "......",
            "......",
            ".RRR..",
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(3, m[0].Cells.Count);
        Assert.AreEqual(3, m[0].LongestRun);
        Assert.IsFalse(m[0].IsLOrT);
    }

    [Test]
    public void Horizontal3_TouchesRightEdge()
    {
        var m = Find(
            "......",
            "......",
            "......",
            "......",
            "......",
            "......",
            "GBYRRR");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(3, m[0].LongestRun);
        Assert.IsTrue(ContainsCell(m[0], 5, 0));
    }

    [Test]
    public void Horizontal3_StartsAtLeftEdge()
    {
        var m = Find(
            "......",
            "......",
            "......",
            "......",
            "......",
            "......",
            "RRRGBY");
        Assert.AreEqual(1, m.Count);
        Assert.IsTrue(ContainsCell(m[0], 0, 0));
    }

    [Test]
    public void Vertical3_TouchesTopEdge()
    {
        var m = Find(
            "..R...",
            "..R...",
            "..R...",
            "......",
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(3, m[0].Cells.Count);
        Assert.IsTrue(ContainsCell(m[0], 2, 6));
        Assert.IsTrue(ContainsCell(m[0], 2, 4));
    }

    [TestCase("RRRR..", 4)]
    [TestCase("RRRRR.", 5)]
    [TestCase("RRRRRR", 6)]
    public void HorizontalLongRun_LengthCorrect(string row, int expected)
    {
        var m = Find(
            "......",
            "......",
            "......",
            row,
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(expected, m[0].LongestRun);
        Assert.AreEqual(expected, m[0].Cells.Count);
    }

    [Test]
    public void NoneRow_NotAMatch()
    {
        var m = Find(
            "RGBYPR",
            "GBYPRG",
            "BY...B",
            "YPRGBY",
            "PRGBYP",
            "RGBYPR",
            "GBYPRG");
        Assert.AreEqual(0, m.Count);
    }

    [Test]
    public void TwoSeparateMatches()
    {
        var m = Find(
            "......",
            "GGG...",
            "......",
            "......",
            "....B.",
            "....B.",
            "....B.");
        Assert.AreEqual(2, m.Count);
    }

    [Test]
    public void ParallelSameColorRows_AreTwoMatches()
    {
        var m = Find(
            "......",
            "......",
            "......",
            "RRR...",
            "RRR...",
            "......",
            "......");
        Assert.AreEqual(2, m.Count);
    }

    [Test]
    public void LShape_OneMatchFiveCells()
    {
        var m = Find(
            "......",
            "R.....",
            "R.....",
            "RRR...",
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(5, m[0].Cells.Count);
        Assert.IsTrue(m[0].IsLOrT);
    }

    [Test]
    public void TShape_OneMatchFiveCells()
    {
        var m = Find(
            "......",
            "RRR...",
            ".R....",
            ".R....",
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(5, m[0].Cells.Count);
        Assert.IsTrue(m[0].IsLOrT);
    }

    [Test]
    public void PlusShape_OneMatchFiveCells()
    {
        var m = Find(
            "......",
            ".R....",
            "RRR...",
            ".R....",
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(5, m[0].Cells.Count);
        Assert.IsTrue(m[0].IsLOrT);
    }

    [Test]
    public void HShape_OneMatchSevenCells()
    {
        var m = Find(
            "......",
            "R.R...",
            "RRR...",
            "R.R...",
            "......",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(7, m[0].Cells.Count);
    }

    [Test]
    public void VerticalJoinsTwoHorizontals_OneMatch()
    {
        var m = Find(
            "......",
            "RRR...",
            "..R...",
            "..R...",
            "RRR...",
            "......",
            "......");
        Assert.AreEqual(1, m.Count);
        Assert.AreEqual(8, m[0].Cells.Count);
    }

    static bool ContainsCell(Match match, int x, int y)
    {
        foreach (Cell c in match.Cells)
            if (c.X == x && c.Y == y) return true;
        return false;
    }
}