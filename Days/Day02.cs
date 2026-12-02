//Day 02

namespace AdventOfCode2026.Days;

public class Day02 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 02");
        string patternString = "roygbv";
        char[] pattern = patternString.ToCharArray();

        char[] program = input.ToCharArray();

        // Part 1
        var part1 = giveDistance(pattern, program);

        
        string progPattern = "rvbgyo";
        string newProgram = "";
        foreach (char c in progPattern)
        {
            for (int i = 0; i < input.Count(f => f == c); i++)
            {
                newProgram += c;
            }
        }

        // Part 2
        var part2 = giveDistance(pattern, newProgram.ToCharArray());

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }

    private int giveDistance(char[] pattern, char[] program)
    {
        int patIndex = 1;
        int distance = 1;

        for (int i = 0; i < program.Length; i++)
        {
            while (program[i] != pattern[patIndex])
            {
                distance++;
                patIndex++;
                if (patIndex == pattern.Length) patIndex = 0;
            }
            distance++;
            patIndex++;
            if (patIndex == pattern.Length) patIndex = 0;
        }

        return distance - 1;
    }
}