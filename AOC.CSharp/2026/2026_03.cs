using System.Reflection.Metadata;

namespace AOC.CSharp;

public static class AOC2026_03
{
    public static long Solve1(string[] lines)
    {
        return Solve(lines, false);
    }

    public static long Solve2(string[] lines)
    {
        return Solve(lines, true);
    }

    private static int Solve(string[] lines, bool rotate)
    {
        int height = lines.Length;
        int width = lines[0].Length;
        int squares = 0;

        for (int xs = 0; xs < width - 1; xs++)
        {
            for (int xe = xs + 1; xe < width; xe++)
            {
                for (int ys = 0; ys < height - 1; ys++)
                {
                    for (int ye = ys + 1; ye < height; ye++)
                    {
                        int cap = rotate ? int.MaxValue : 1;
                        int minDim = Math.Min(Math.Min(ye - ys, xe - xs), cap);

                        bool isSquare = (xe - xs) == (ye - ys);
                        if (isSquare)
                        {
                            for (int rotation = 0; rotation < minDim; rotation++)
                            {
                                bool ul = lines[ys][xs + rotation] == '#';
                                bool ur = lines[ys + rotation][xe] == '#';
                                bool ll = lines[ye - rotation][xs] == '#';
                                bool lr = lines[ye][xe - rotation] == '#';

                                bool found = ul && ur && ll && lr;
                                squares += found ? 1 : 0;
                            }
                        }
                    }
                }
            }
        }

        return squares;
    }
}
