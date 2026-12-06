//Day 04

using System.Collections;
using System.Text;

namespace AdventOfCode2026.Days;

public class Day04 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 04");

        string[] lines = input.Split('\n');

            // rgbrgbrgbr    - rgb
            // ?rv           - vr
            // o??v???y      - o?yv?
            // ??bg?v??      - ?vbg
            // ??b?????      - b
            // ???           - ?

        char[] options = ['r', 'o', 'y', 'g', 'b', 'v', '?'];
        int instructionCount = 0;
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();

            instructionCount += GetInstructionCount(line);
        }

        // Part 1
        var part1 = instructionCount;

        string longInput = string.Concat(
            input.Where(c => !char.IsWhiteSpace(c))
        );

        // Part 2
        var part2 = GetInstructionCount(longInput);

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }

    private int GetInstructionCount(string input)
    {
        for (int length = 1; length <= input.Length; length++)
        {
            char[] barcode = new char[length];
            bool solved = true;

            for (int j = 0; j < input.Length; j++)
            {
                char currentChar = input[j];
                if (currentChar == '?') continue;

                int barcodeIndex = j % length;

                if (barcode[barcodeIndex] == '\0')
                {
                    barcode[barcodeIndex] = currentChar;
                }
                else if (barcode[barcodeIndex] != currentChar)
                {
                    solved = false;
                    break;
                }
            }

            if (solved)
            {
                // for (int j = 0; j < barcode.Length; j++)
                // {
                //     if (barcode[j] == '\0')
                //     {
                //         barcode[j] = 'x';
                //     }
                // }
                // Console.WriteLine(new string(barcode));
                return length;
            }
        }
        return input.Length;
    }
}