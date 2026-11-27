namespace AOC.CSharp;

public static class AOC2024_05
{
    public static long Solve1(string[] lines)
    {
        Parsed parsed = Parse(lines);
        int sum = 0;

        foreach (string line in parsed.SecondHalf)
        {
            int[] splits = line.Split(",").Select(int.Parse).ToArray();
            bool valid = true;

            // Need a fresh copy for each case
            var depsCopy = parsed.Deps.ToDictionary(x => x.Key, x => x.Value.ToHashSet());

            HashSet<int> caseValues = splits.ToHashSet();
            foreach (var kvp in depsCopy)
            {
                foreach (var depVal in kvp.Value)
                {
                    if (!caseValues.Contains(depVal))
                    {
                        // Remove dependency values that do not matter for this case
                        kvp.Value.Remove(depVal);
                    }
                }
            }

            foreach (int val in splits)
            {
                var myDeps = depsCopy.GetValueOrDefault(val) ?? new HashSet<int>();
                if (myDeps?.Count != 0)
                {
                    valid = false;
                }

                foreach (var kvp in depsCopy)
                {
                    kvp.Value.Remove(val);
                }
            }

            if (valid)
            {
                sum += splits[splits.Length / 2];
            }
        }

        return sum;
    }

    public static long Solve2(string[] lines)
    {
        Parsed parsed = Parse(lines);
        int sum = 0;
        List<int[]> invalid = new();

        foreach (string line in parsed.SecondHalf)
        {
            int[] splits = line.Split(",").Select(int.Parse).ToArray();
            bool valid = true;

            // Need a fresh copy for each case
            var depsCopy = parsed.Deps.ToDictionary(x => x.Key, x => x.Value.ToHashSet());

            HashSet<int> caseValues = splits.ToHashSet();
            foreach (var kvp in depsCopy)
            {
                foreach (var depVal in kvp.Value)
                {
                    if (!caseValues.Contains(depVal))
                    {
                        // Remove dependency values that do not matter for this case
                        kvp.Value.Remove(depVal);
                    }
                }
            }

            foreach (int val in splits)
            {
                var myDeps = depsCopy.GetValueOrDefault(val) ?? new HashSet<int>();
                if (myDeps?.Count != 0)
                {
                    valid = false;
                }

                foreach (var kvp in depsCopy)
                {
                    kvp.Value.Remove(val);
                }
            }

            if (!valid)
            {
                invalid.Add(splits);
            }
        }

        foreach (var x in invalid)
        {
            bool changed = true;
            while (changed)
            {
                changed = false;
                for (int i = 0; i < x.Length - 1; i++)
                {
                    for (int j = i + 1; j < x.Length; j++)
                    {
                        int val1 = x[i];
                        int val2 = x[j];
                        var val1Deps = parsed.Deps.GetValueOrDefault(val1);
                        if (val1Deps != null && val1Deps.Contains(val2))
                        {
                            x[i] = val2;
                            x[j] = val1;
                            changed = true;
                        }
                    }
                }
            }

            sum += x[x.Length / 2];
        }

        return sum;
    }

    private static Parsed Parse(string[] lines)
    {
        bool firstHalf = true;
        Dictionary<int, HashSet<int>> deps = new();
        List<string> secondHalf = new();
        int sum = 0;

        foreach (string line in lines)
        {
            if (line == "")
            {
                firstHalf = false;
            }
            else if (firstHalf)
            {
                int[] splits = line.Split("|").Select(int.Parse).ToArray();
                int val1 = splits[0];
                int val2 = splits[1];

                HashSet<int> set;
                if (!deps.TryGetValue(val2, out set))
                {
                    set = new();
                    deps.Add(val2, set);
                }

                set.Add(val1);
            }
            else
            {
                secondHalf.Add(line);
            }
        }

        return new Parsed(deps, secondHalf.ToArray());
    }

    private record Parsed(Dictionary<int, HashSet<int>> Deps, string[] SecondHalf);
}
