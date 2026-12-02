using System.IO;
using System.Linq;
using Tools;

namespace Advent_of_Code.Year2026;

public class Day1 : IAdventDay
{
    public string Name => "1. 12. 2026";

    private static string GetInput() => File.ReadAllText("2026/Resources/day1.txt");

    public string Solve()
    {
        var ids = GetInput().SplitToLines().Select(long.Parse).ToList();
        var mostCommon = ids.GroupBy(i => i).OrderByDescending(g => g.Count()).Select(g => g.Key).Take(3).ToArray();

        return (mostCommon[0] * mostCommon[1] * mostCommon[2]).ToString();
    }

    public string SolveAdvanced()
    {
        var ids = GetInput().SplitToLines().Select(long.Parse).ToList();
        var leastCommon = ids.GroupBy(i => i).OrderBy(g => g.Count()).Select(g => g.Key).Take(3).ToArray();;

        return (leastCommon[0] * leastCommon[1] * leastCommon[2]).ToString();
    }
}
