namespace AOC.CSharp;

public static class AOC2026_02
{
    private static readonly char[] Chars = ['r', 'o', 'y', 'g', 'b', 'v'];

    public static long Solve1(string[] lines)
    {
        int totalDistance = 0;

        string line = "r" + lines[0];
        for (int i = 0; i < line.Length - 1; i++)
        {
            char start = line[i];
            char end = line[i + 1];
            int dist = GetDistance(start, end);
            totalDistance += dist;
        }

        return totalDistance;
    }

    public static long Solve2(string[] lines)
    {
        Dictionary<char, int> counts = new()
        {
            { Chars[0], 0 },
            { Chars[1], 0 },
            { Chars[2], 0 },
            { Chars[3], 0 },
            { Chars[4], 0 },
            { Chars[5], 0 },
        };

        int remainingChars = 0;
        string line = lines[0];
        for (int i = 0; i < line.Length; i++)
        {
            counts[line[i]]++;
            remainingChars++;
        }

        char currChar = 'r';
        int totalDistance = 0;

        while (remainingChars > 0)
        {
            int startIdx = 0;
            for (int i = 0; i < Chars.Length; i++)
            {
                if (currChar == Chars[i])
                {
                    startIdx = i;
                    break;
                }
            }

            bool done = false;
            char bestOption = Chars[startIdx];

            while (!done)
            {
                int countOfChoice = counts.GetValueOrDefault(bestOption);
                if (countOfChoice > 0)
                {
                    counts[bestOption]--;
                    remainingChars--;
                    int dist = GetDistance(currChar, bestOption);
                    totalDistance += dist;
                    currChar = bestOption;
                    done = true;
                }
                else
                {
                    startIdx--;
                    if (startIdx < 0)
                    {
                        startIdx = Chars.Length - 1;
                    }
                    bestOption = Chars[startIdx];
                }
            }
        }

        return totalDistance;
    }

    private static int GetDistance(char start, char end)
    {
        int? startIdx = null;
        for (int i = 0; i < Chars.Length && startIdx == null; i++)
        {
            if (Chars[i] == start)
            {
                startIdx = i;
            }
        }

        int? endIdx = null;
        for (int i = 0; i < Chars.Length && endIdx == null; i++)
        {
            if (Chars[i] == end)
            {
                endIdx = i;
            }
        }

        if (endIdx <= startIdx)
        {
            endIdx += 6;
        }

        return endIdx!.Value - startIdx!.Value;
    }
}
