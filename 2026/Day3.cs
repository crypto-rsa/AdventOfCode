using System.IO;
using System.Linq;
using Tools;

namespace Advent_of_Code.Year2026;

public class Day3 : IAdventDay
{
    public string Name => "3. 12. 2026";

    private static string GetInput() => File.ReadAllText("2026/Resources/day3.txt");

    public string Solve()
    {
        var grid = new Grid<bool>(GetInput().ParseAsGrid(c => c == '#'));

        int total = 0;

        for (int row = 0; row < grid.Height; row++)
        {
            for (int col = 0; col < grid.Width; col++)
            {
                for (int size = 1; size <= System.Math.Min(grid.Height - row - 1, grid.Width - col - 1); size++)
                {
                    if (grid[(row, col)] && grid[(row + size, col)] && grid[(row, col + size)] && grid[(row + size, col + size)])
                    {
                        total++;
                    }
                }
            }
        }

        return total.ToString();
    }

    public string SolveAdvanced()
    {
        var grid = new Grid<bool>(GetInput().ParseAsGrid(c => c == '#'));
        int total = 0;

        for (int row = 0; row < grid.Height; row++)
        {
            for (int col = 0; col < grid.Width; col++)
            {
                for (int rowOffset = 1; rowOffset <= grid.Height - row - 1; rowOffset++)
                {
                    if( col + rowOffset >= grid.Width )
                        break;

                    for (int colOffset = 0; colOffset <= grid.Width - col - 1; colOffset++)
                    {
                        if(row - colOffset < 0 )
                            break;

                        GridPosition[] corners =
                        [
                            (row, col),
                            (row + rowOffset, col + colOffset),
                            (row - colOffset, col + rowOffset),
                            (row + rowOffset - colOffset, col + colOffset + rowOffset),
                        ];

                        if (corners.All(p => grid.IsValid(p) && grid[p]))
                        {
                            total++;
                        }
                    }
                }
            }
        }

        return total.ToString();
    }
}
