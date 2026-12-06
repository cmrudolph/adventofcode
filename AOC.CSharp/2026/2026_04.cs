namespace AOC.CSharp;

public static class AOC2026_04
{
    private static readonly char[] Chars = ['r', 'o', 'y', 'g', 'b', 'v'];

    public static long Solve1(string[] lines)
    {
        int sum = 0;

        foreach (string line in lines)
        {
            int best = int.MaxValue;
            Recurse(line.ToCharArray(), 0, ref best);
            sum += best;
        }

        return sum;
    }

    public static long Solve2(string[] lines)
    {
        return -1;
    }

    private static void Recurse(char[] line, int idx, ref int best)
    {
        // Console.WriteLine("REC :: {0} | {1} | {2}", new string(line), idx, best);

        if (idx == line.Length)
        {
            int cost = Cost(line);
            if (cost < best)
            {
                best = cost;
            }

            return;
        }

        if (line[idx] == '?')
        {
            for (int i = 0; i < Chars.Length; i++)
            {
                line[idx] = Chars[i];
                Recurse(line, idx + 1, ref best);
            }

            line[idx] = '?';
        }
        else
        {
            Recurse(line, idx + 1, ref best);
        }
    }

    private static int Cost(char[] line)
    {
        bool IsValid(char[] substr)
        {
            int subidx = 0;
            for (int j = 0; j < line.Length; j++)
            {
                if (subidx >= substr.Length)
                {
                    subidx = 0;
                }

                if (line[j] != substr[subidx])
                {
                    return false;
                }

                subidx++;
            }

            return true;
        }

        for (int i = 1; i <= line.Length; i++)
        {
            char[] substr = line.Take(i).ToArray();
            bool valid = IsValid(substr);

            // Console.WriteLine(
            //     "C :: {0} | {1} | {2} | {3}",
            //     new string(line),
            //     i,
            //     new string(substr),
            //     valid
            // );

            if (valid)
            {
                return i;
            }
        }

        return int.MaxValue;
    }
}
