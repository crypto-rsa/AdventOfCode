using System.IO;
using System.Linq;

namespace Advent_of_Code.Year2026;

public class Day2 : IAdventDay
{
    public string Name => "2. 12. 2026;";

    private static string GetInput() => File.ReadAllText("2026/Resources/day2.txt");

    private const string Sequence = "roygbv";

    public string Solve()
    {
        long totalDistance = 0;
        int currentIndex = 0;

        foreach (char c in GetInput())
        {
            int nextIndex = Sequence.IndexOf(c, currentIndex + 1);

            if (nextIndex >= 0)
            {
                totalDistance += nextIndex - currentIndex;
            }
            else
            {
                nextIndex = Sequence.IndexOf(c);
                totalDistance += Sequence.Length - currentIndex +  nextIndex;
            }

            currentIndex = nextIndex;
        }

        return totalDistance.ToString();
    }

    public string SolveAdvanced()
    {
        var counts = GetInput().GroupBy(c => c).ToDictionary(g => Sequence.IndexOf(g.Key), g => g.Count());

        foreach (int i in Enumerable.Range(0, Sequence.Length))
        {
            counts.TryAdd(i, 0);
        }

        long totalDistance = 0;
        int currentIndex = 0;

        while (counts.Values.Sum() > 0)
        {
            int nextIndex = Enumerable.Range(0, Sequence.Length)
                .Select(i => (Sequence.Length + currentIndex - i) % Sequence.Length)
                .First(i => counts[i] > 0);

            totalDistance += (nextIndex - (currentIndex + 1) + Sequence.Length) % Sequence.Length + 1;
            counts[nextIndex]--;
            currentIndex = nextIndex;
        }

        return totalDistance.ToString();
    }
}
