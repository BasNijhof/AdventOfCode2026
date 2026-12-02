//Day template

namespace AdventOfCode_2026.Days;

public class Day01 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 01");

        string[] lines = input.Split('\n');

        // Part 1

        Dictionary<int,int> counts = new();
        var topThree = new(int num, int val) [] {(0,0), (0,0),(0,0)};

        for (int i = 0; i < lines.Length; i++)
        {
            int num = Int32.Parse(lines[i]);
            if (counts.ContainsKey(num))
            {
                counts[num] = counts[num] + 1;
            } else
            {
                counts[num] = 1;
            }
        }

        var sortedNums = counts.OrderByDescending(x => x.Value).Select(x => x.Key).ToList();

        var part1 = $"{sortedNums[0]*sortedNums[1]*sortedNums[2]}";

        sortedNums.Reverse();
        // Part 2
        var part2 = $"{sortedNums[0]*sortedNums[1]*sortedNums[2]}";;

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }
}