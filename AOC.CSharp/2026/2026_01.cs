namespace AOC.CSharp;

public static class AOC2026_01
{
    public static long Solve1(string[] lines)
    {
        return lines
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count())
            .OrderByDescending(x => x.Value)
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);
    }

    public static long Solve2(string[] lines)
    {
        return lines
            .Select(int.Parse)
            .GroupBy(x => x)
            .ToDictionary(x => x.Key, x => x.Count())
            .OrderBy(x => x.Value)
            .Select(x => x.Key)
            .Take(3)
            .Aggregate((x, y) => x * y);
    }
}
