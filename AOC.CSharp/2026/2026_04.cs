namespace AOC.CSharp;

public static class AOC2026_04
{
    private static readonly char[] Chars = ['r', 'o', 'y', 'g', 'b', 'v'];

    public static long Solve1(string[] lines)
    {
        int sum = 0;

        foreach (string line in lines)
        {
            int result = Solve(line);
            sum += result;
        }

        return sum;
    }

    public static long Solve2(string[] lines)
    {
        string line = string.Join("", lines);
        return Solve(line);
    }

    private static int Solve(string line)
    {
        int origLen = line.Length;
        string paddedLine = line + new string('?', origLen);

        for (int i = 1; i < line.Length; i++)
        {
            bool valid = IsValid(paddedLine, origLen, i);
            if (valid)
            {
                // Traverse optimistically, so first success is the best solution
                return i;
            }
        }

        // Worst case = no repetition
        return line.Length;
    }

    private static bool IsValid(string line, int origLen, int interval)
    {
        int rounds = Convert.ToInt32(Math.Ceiling((origLen * 1.0m) / interval));

        for (int i = 0; i < interval; i++)
        {
            HashSet<char> seen = new();

            // i = STARTING POSITION
            for (int j = 0; j < rounds; j++)
            {
                int pos = i + (j * interval);
                char c = line[pos];
                if (c != '?')
                {
                    seen.Add(c);
                }
            }

            if (seen.Count > 1)
            {
                return false;
            }
        }

        return true;
    }
}
