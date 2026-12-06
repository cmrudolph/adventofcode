using AOC.CSharp;
using FluentAssertions;
using NUnit.Framework;

namespace AOC.Tests.AOC2026;

public class Tests2026
{
    public class Day01
    {
        [Test, Property("Speed", "Fast")]
        public void _1_Sample() => Sample(186276, AOC2026_01.Solve1, "01");

        [Test, Property("Speed", "Fast")]
        public void _1_Actual() => Actual(30132480, AOC2026_01.Solve1, "01");

        [Test, Property("Speed", "Fast")]
        public void _2_Sample() => Sample(193050, AOC2026_01.Solve2, "01");

        [Test, Property("Speed", "Fast")]
        public void _2_Actual() => Actual(13971330, AOC2026_01.Solve2, "01");
    }

    public class Day02
    {
        [TestCase("roygbv", 11)]
        [TestCase("vbgyor", 30)]
        [TestCase("vvvvvv", 35)]
        [Property("Speed", "Fast")]
        public void _1_Sample(string line, int expected)
        {
            long result = AOC2026_02.Solve1([line]);
            result.Should().Be(expected);
        }

        [Test, Property("Speed", "Fast")]
        public void _1_Actual() => Actual(3315L, AOC2026_02.Solve1, "02");

        [TestCase("vrvbvg", 33)]
        [TestCase("groovyyoyo", 55)]
        [TestCase("roygbvroygbvroygbv", 103)]
        [Property("Speed", "Fast")]
        public void _2_Sample(string line, int expected)
        {
            long result = AOC2026_02.Solve2([line]);
            result.Should().Be(expected);
        }

        [Test, Property("Speed", "Fast")]
        public void _2_Actual() => Actual(5407L, AOC2026_02.Solve2, "02");
    }

    public class Day03
    {
        [Test, Property("Speed", "Fast")]
        public void _1_Sample() => Sample(2L, AOC2026_03.Solve1, "03");

        [Test, Property("Speed", "Fast")]
        public void _1_Actual() => Actual(327L, AOC2026_03.Solve1, "03");

        [Test, Property("Speed", "Fast")]
        public void _2_Sample() => Sample(3L, AOC2026_03.Solve2, "03");

        [Test, Property("Speed", "Fast")]
        public void _2_Actual() => Actual(1242L, AOC2026_03.Solve2, "03");
    }

    public class Day04
    {
        [TestCase("rb", 2)]
        [TestCase("rgbrgbrgbr", 3)]
        [TestCase("?rv", 2)]
        [TestCase("o??v???y", 5)]
        [TestCase("??bg?v??", 4)]
        [TestCase("??b?????", 1)]
        [TestCase("???", 1)]
        [Property("Speed", "Fast")]
        public void _1_Sample(string line, int expected)
        {
            long result = AOC2026_04.Solve1([line]);
            result.Should().Be(expected);
        }

        [Test, Property("Speed", "Fast")]
        public void _1_Actual() => Actual(7995, AOC2026_04.Solve1, "04");

        [Test, Property("Speed", "Fast")]
        public void _2_Sample() => Sample(29, AOC2026_04.Solve2, "04");

        [Test, Property("Speed", "Fast")]
        public void _2_Actual() => Actual(1813, AOC2026_04.Solve2, "04");
    }

    // public class Day05
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(3, AOC2026_05.Solve1, "05");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(720, AOC2026_05.Solve1, "05");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(14, AOC2026_05.Solve2, "05");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(357608232770687L, AOC2026_05.Solve2, "05");
    // }
    //
    // public class Day06
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(4277556, AOC2026_06.Solve1, "06");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(3525371263915L, AOC2026_06.Solve1, "06");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(3263827, AOC2026_06.Solve2, "06");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(6846480843636L, AOC2026_06.Solve2, "06");
    // }
    //
    // public class Day07
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(21, AOC2026_07.Solve1, "07");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(1609, AOC2026_07.Solve1, "07");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(40, AOC2026_07.Solve2, "07");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(0, AOC2026_07.Solve2, "07");
    // }
    //
    // public class Day08
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(40, AOC2026_08.Solve1, "08");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(135169, AOC2026_08.Solve1, "08");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(25272, AOC2026_08.Solve2, "08");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(302133440, AOC2026_08.Solve2, "08");
    // }
    //
    // public class Day09
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(50, AOC2026_09.Solve1, "09");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(4755278336, AOC2026_09.Solve1, "09");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(0, AOC2026_09.Solve2, "09");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(0, AOC2026_09.Solve2, "09");
    // }
    //
    // public class Day10
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(0, AOC2026_10.Solve1, "10");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(0, AOC2026_10.Solve1, "10");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(0, AOC2026_10.Solve2, "10");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(0, AOC2026_10.Solve2, "10");
    // }
    //
    // public class Day11
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(5, AOC2026_11.Solve1, "11A");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(574, AOC2026_11.Solve1, "11");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(2, AOC2026_11.Solve2, "11B");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(0, AOC2026_11.Solve2, "11");
    // }
    //
    // public class Day12
    // {
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Sample() => Sample(0, AOC2026_12.Solve1, "12");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _1_Actual() => Actual(0, AOC2026_12.Solve1, "12");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Sample() => Sample(0, AOC2026_12.Solve2, "12");
    //
    //     [Test, Property("Speed", "Fast")]
    //     public void _2_Actual() => Actual(0, AOC2026_12.Solve2, "12");
    // }

    private static void Actual<T>(T expected, Func<string[], T> solver, string day)
    {
        TestUtils.Test(expected, solver, TestUtils.ReadInput("2026", day, "actual"));
    }

    private static void Sample<T>(T expected, Func<string[], T> solver, string day)
    {
        TestUtils.Test(expected, solver, TestUtils.ReadInput("2026", day, "sample"));
    }
}
