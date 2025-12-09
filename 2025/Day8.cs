using System.Collections.Generic;
using System.IO;
using System.Linq;
using Tools;

namespace Advent_of_Code.Year2025;

public class Day8 : IAdventDay
{
    public string Name => "8. 12. 2025";

    private static string[] GetInput() => File.ReadAllLines("2025/Resources/day8.txt");

    private record struct Position(long X, long Y, long Z);

    private static Position Parse(string input)
    {
        var parts = input.Split(',');

        return new Position(long.Parse(parts[0]), long.Parse(parts[1]), long.Parse(parts[2]));
    }

    private static long GetDistance(Position a, Position b) => (a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y) + (a.Z - b.Z) * (a.Z - b.Z);

    private static (List<Position> Positions, LongHeap<(int IndexA, int IndexB)> Distances, List<int> Components) PrepareData()
    {
        var positions = GetInput().Select(Parse).ToList();
        var distances = new LongHeap<(int IndexA, int IndexB)>();

        for (int i = 0; i < positions.Count; i++)
        {
            for (int j = i + 1; j < positions.Count; j++)
            {
                distances.Push((i, j), GetDistance(positions[i], positions[j]));
            }
        }

        var components = Enumerable.Range(0, positions.Count).Select(i => i).ToList();

        return (positions, distances, components);
    }

    public string Solve()
    {
        var (_, distances, components) = PrepareData();

        const int connections = 1000;

        for (int i = 0; i < connections; i++)
        {
            var shortest = distances.Pop();
            int sourceComponent = components[shortest.IndexB];

            for (int j = 0; j < components.Count; j++)
            {
                if (components[j] == sourceComponent)
                {
                    components[j] = components[shortest.IndexA];
                }
            }
        }

        return components
            .GroupBy(c => c)
            .OrderByDescending(g => g.Count())
            .Take(3)
            .Aggregate(1L, (prod, group) => prod * group.Count())
            .ToString();
    }

    public string SolveAdvanced()
    {
        var (positions, distances, components) = PrepareData();

        while (true)
        {
            var shortest = distances.Pop();
            int sourceComponent = components[shortest.IndexB];
            bool hasMoreComponents = false;

            for (int j = 0; j < components.Count; j++)
            {
                if (components[j] == sourceComponent)
                {
                    components[j] = components[shortest.IndexA];
                }

                if (components[j] != components[shortest.IndexA])
                {
                    hasMoreComponents = true;
                }
            }

            if (!hasMoreComponents)
                return (positions[shortest.IndexA].X * positions[shortest.IndexB].X).ToString();
        }
    }
}
