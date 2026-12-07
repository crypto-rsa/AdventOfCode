using System.IO;
using System.Linq;
using Tools;

namespace Advent_of_Code.Year2026;

public class Day4 : IAdventDay
{
    public string Name => "4. 12. 2026";

    private static string GetInput() => File.ReadAllText("2026/Resources/day4.txt");

    private static int GetShortestPatternLength(string input)
    {
        for (int patternLength = 1;; patternLength++)
        {
            bool isCompatible = input
                .Index()
                .GroupBy(i => i.Index % patternLength)
                .All(g => g.Select(i => i.Item).Where(c => c != '?').Distinct().Count() <= 1);

            if (isCompatible)
                return patternLength;
        }
    }

    public string Solve() => GetInput().SplitToLines().Sum(GetShortestPatternLength).ToString();

    public string SolveAdvanced()
    {
        var input = GetInput().Replace(System.Environment.NewLine, string.Empty).Trim();

        return GetShortestPatternLength(input).ToString();
    }
}
