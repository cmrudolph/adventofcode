namespace AOC.CSharp;

public static class AOC2026_05
{
    public static long Solve1(string[] lines)
    {
        HashSet<int> seen = new();

        string[] splits = lines[0]
            .Split(" ")
            .Select(x => x.Replace("[", "").Replace("]", ""))
            .ToArray();

        string Execute(string curr, string inst)
        {
            if (inst.Length == 1)
            {
                return curr == "0" ? inst : curr + inst;
            }
            if (inst == "bksp")
            {
                return curr.Length == 1 ? "0" : curr.Substring(0, curr.Length - 1);
            }

            if (inst == "oct")
            {
                return Convert.ToString(int.Parse(curr), 8);
            }

            if (inst.StartsWith("*"))
            {
                return (int.Parse(curr) * int.Parse(inst[1..])).ToString();
            }

            if (inst.StartsWith("/"))
            {
                return (int.Parse(curr) / int.Parse(inst[1..])).ToString();
            }

            if (inst.Contains("->"))
            {
                char oldChar = inst[0];
                char newChar = inst[3];
                return curr.Replace(oldChar, newChar);
            }

            return null;
        }

        for (int i = 0; i < splits.Length; i++)
        {
            for (int j = 0; j < splits.Length; j++)
            {
                for (int k = 0; k < splits.Length; k++)
                {
                    string inst1 = splits[i];
                    string inst2 = splits[j];
                    string inst3 = splits[k];

                    string result = "0";
                    result = Execute(result, inst1);
                    result = Execute(result, inst2);
                    result = Execute(result, inst3);

                    seen.Add(int.Parse(result));
                }
            }
        }

        return seen.Aggregate(0, (x, y) => x + y);
    }

    public static long Solve2(string[] lines)
    {
        return -1;
    }
}
