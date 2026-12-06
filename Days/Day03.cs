//Day 03

namespace AdventOfCode2026.Days;

public class Day03 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 03");

        string[] lines = input.Split('\n');
        int squares = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            int topLeft = line.IndexOf('#');
            while (topLeft != -1)
            {
                int topRight = line.IndexOf('#',topLeft + 1);
                if (topRight == -1) break;

                while (topRight != -1)
                {
                    if (i + topRight - topLeft >= lines.Length)  break;
                    char[] bottomLineChars = lines[i + topRight - topLeft].ToCharArray();
                    if (bottomLineChars[topLeft] == '#' && bottomLineChars[topRight] == '#')
                    {
                        squares++;
                    }
                    if (topRight == line.Length - 1) break;
                    topRight = line.IndexOf('#', topRight + 1);
                }
                topLeft = line.IndexOf('#',topLeft + 1);
            }
        }

        // Part 1
        var part1 = squares;

        squares = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            (int x, int y) topLeft = (line.IndexOf('#'), i);
            while (topLeft.x != -1)
            {
                for (int j = i; j < lines.Length; j++)
                {
                    (int x, int y) topRight = (lines[j].Trim().IndexOf('#',topLeft.x + 1), j);
                    while (topRight.x != -1)
                    {
                        int dx = topRight.x - topLeft.x;
                        int dy = topRight.y - topLeft.y;
                        (int x, int y) botLeft = (topLeft.x - dy, topLeft.y + dx);
                        (int x, int y) botRight = (topRight.x - dy, topRight.y + dx);
                        if (botRight.y >= lines.Length || botLeft.x < 0) break;
                        if (
                            lines[botLeft.y].ToCharArray()[botLeft.x] == '#' &&
                            lines[botRight.y].ToCharArray()[botRight.x] == '#'
                        )
                        {
                            squares++;
                        }
                        topRight.x = lines[j].Trim().IndexOf('#', topRight.x + 1);
                    }
                }
                topLeft.x = line.IndexOf('#',topLeft.x + 1);
            }
        }


        // Part 2
        var part2 = squares;

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }
}