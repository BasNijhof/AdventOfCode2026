
using System.Text.RegularExpressions;

namespace AdventOfCode2026.Days;

public class Day05 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 05");

        string[] buttons = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);

        HashSet<int> numbers = [0];

        // One, two and three button presses
        foreach (string button1 in buttons)
        {
            int num1 = PressButton(0, button1);

            if (num1 == -1)
                continue;

            numbers.Add(num1);

            foreach (string button2 in buttons)
            {
                int num2 = PressButton(num1, button2);

                if (num2 == -1)
                    continue;

                numbers.Add(num2);

                foreach (string button3 in buttons)
                {
                    int num3 = PressButton(num2, button3);

                    if (num3 == -1)
                        continue;

                    numbers.Add(num3);
                }
            }
        }

        int sum = 0;

        foreach (int n in numbers)
        {
            sum += n;
        }

        var part1 = sum;

        numbers.Clear();
        Queue<int> queue = new();

        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            foreach (string button in buttons)
            {
                int newNum = PressButton(current, button);

                if (newNum == -1)
                    continue;

                if (newNum > 9999)
                    continue;

                if (numbers.Add(newNum))
                {
                    queue.Enqueue(newNum);
                }
            }
        }

        sum = 0;

        foreach (int n in numbers)
        {
            sum += n;
        }




        var part2 = sum;

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }

    private int PressButton(int num, string button)
    {
        //[/2] [0->1] [1->9] [bksp] [*5] [2] [9] [*8] [oct]
        int newNum = num;

        if (button.StartsWith("[/"))
        {
            newNum /= button[2] - '0';
        }
        else if (button.Contains("->"))
        {
            string numString = newNum.ToString();
            numString = numString.Replace(button[1], button[^2]);
            newNum = int.Parse(numString);
        }
        else if (button == "[bksp]")
        {
            string numString = newNum.ToString();

            if (numString.Length <= 1 || numString == "-")
            {
                newNum = 0;
            }
            else
            {
                numString = numString.Substring(0, numString.Length - 1);

                if (numString == "-")
                    newNum = 0;
                else
                    newNum = int.Parse(numString);
            }
        }
        else if (button.StartsWith("[*"))
        {
            newNum *= button[2] - '0';
        }
        else if (button.Length == 3 &&
            button[0] == '[' &&
            char.IsDigit(button[1]) &&
            button[2] == ']')
        {
            newNum *= 10;
            newNum += button[1] - '0';
        }
        else if (button == "[oct]")
        {
            int div = 1;

            while (div < newNum)
            {
                div *= 8;
            }

            string newNumStr = "";

            while (div > 1)
            {
                div /= 8;
                newNumStr += (newNum / div).ToString();
                newNum %= div;
            }

            newNum = newNumStr.Length == 0 ? 0 : int.Parse(newNumStr);
        }
        else
        {
            newNum = -1;
        }

        return newNum;
    }
}