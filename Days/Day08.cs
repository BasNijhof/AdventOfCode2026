//Day 08

using System.Text;

namespace AdventOfCode2026.Days;

public class Day08 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 08");

        string[] lines = input.Split('\n');

        string seed = lines[0][(lines[0].IndexOf(':') + 2)..].Trim();
        int start = Int32.Parse(lines[1][(lines[1].IndexOf(':') + 2)..].Trim());
        int length = Int32.Parse(lines[2][(lines[2].IndexOf(':') + 2)..].Trim());
        StringBuilder sb = new StringBuilder(seed);
        int step = 1;

        while (sb.Length < start + length)
        {
            string toAppend = new string(sb.ToString().Substring(step-1,step).Reverse().ToArray());
            
            sb.Append(toAppend);

            step++;
        }

        string password = sb.ToString().Substring(start-1, length);

        // Part 1
        var part1 = password;

        // Part 2
        var part2 = GetPassword(seed, start + 100000000000000L, length);

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }


    static long GetLength(long seedLength, long steps)
    {
        return seedLength + steps * (steps + 1) / 2;
    }

    static char GetCharAt(string seed, long index)
    {
        while (index >= seed.Length)
        {
            // Find the step containing this index.
            long low = 1;
            long high = 1;

            while (GetLength(seed.Length, high) <= index)
                high *= 2;

            while (low < high)
            {
                long mid = low + (high - low) / 2;

                if (GetLength(seed.Length, mid) > index)
                    high = mid;
                else
                    low = mid + 1;
            }

            long step = low;

            // Length before this step.
            long before = GetLength(seed.Length, step - 1);

            // Map the index back to the original string.
            index = 2 * step - 2 - (index - before);
        }

        return seed[(int)index];
    }

    static string GetPassword(string seed, long start, int length)
    {
        StringBuilder password = new StringBuilder(length);

        for (int i = 0; i < length; i++)
        {
            password.Append(GetCharAt(seed, start - 1 + i));
        }

        return password.ToString();
    }

}