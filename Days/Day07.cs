//Day 07

namespace AdventOfCode2026.Days;

public class Day07 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 07");

        string[] lines = input.Split('\n');

    // A is at 10606,13707
    // B is +17,-161 from A
    // C is -91,+60 from D
    // E is at 10379,13888
    // G is +0,-0 from H
    // SHOVEL is between F and C
    // F is at 9960,13817
    // D is between E and B

        Dictionary<string, int> pointIndices = [];
        List<Equation> equations = [];

        void CheckIndex(string id)
        {
            if (!pointIndices.ContainsKey(id))
            {
                pointIndices[id] = pointIndices.Count;
            }
        }

        foreach (string line in lines)
        {
            string[] words = line.Trim().Split(' ');

            // Give each id a column
            string id = words[0];
            CheckIndex(id);   

            Equation e = new();

            switch (words[2])
            {
                case "at":
                    string[] posString = words[3].Split(',');
                    double x = Double.Parse(posString[0]);
                    double y = Double.Parse(posString[1]);
                    e.AddCoefficient(pointIndices[id], 1);
                    e.RHS = (x, y);
                    break;
                case "between":
                    string aId = words[3];
                    string bId = words[5];
                    CheckIndex(aId);
                    CheckIndex(bId);
                    e.AddCoefficient(pointIndices[aId], -1);
                    e.AddCoefficient(pointIndices[bId], -1);
                    e.AddCoefficient(pointIndices[id], 2);
                    e.RHS = (0,0);
                    break;
                default:
                    // Offset points
                    string[] offsetString = words[2].Split(',');
                    int dx = Int32.Parse(offsetString[0]);
                    int dy = Int32.Parse(offsetString[1]);
                    string p = words[4];
                    // id - p = offset
                    CheckIndex(p);
                    e.AddCoefficient(pointIndices[id], 1);
                    e.AddCoefficient(pointIndices[p], -1);
                    e.RHS = (dx, dy);
                    break;
            }
            equations.Add(e);
        }

        int m = equations.Count;
        int n = pointIndices.Count;

        double[,] matrix = new double[m, n + 2];

        for (int i = 0; i < m; i++)
        {
            Equation e = equations[i];
            foreach (var coefficient in e.Coefficients)
            {
                matrix[i,coefficient.Key] = coefficient.Value;
            }
            matrix[i,n] = e.RHS.x;
            matrix[i,n+1] = e.RHS.y;
        }

        int FindMaxRow(int c, int startRow)
        {
            int row = -1;

            for (int i = startRow; i < matrix.GetLength(0); i++)
            {
                if (row == -1 ||
                    Math.Abs(matrix[i, c]) > Math.Abs(matrix[row, c]))
                {
                    row = i;
                }
            }

            return row == -1 || Math.Abs(matrix[row, c]) < 1e-9 ? -1 : row;
        }

        void SwapRows(int r1, int r2)
        {
            for (int i = 0; i < matrix.GetLength(1); i++)
            {
                (matrix[r1, i], matrix[r2, i]) =
                    (matrix[r2, i], matrix[r1, i]);
            }
        }

        // Gaussian elimination
        int r = 0;
        int c = 0;
        // Dictionary<int, int> pivotRows = [];

        while (r < m && c < n)
        {
            // Find pivot
            int maxRow = FindMaxRow(c, r);

            if (maxRow == -1)
            {
                c++;
                continue;
            }

            // Swap pivot row
            SwapRows(r, maxRow);

            // Normalize pivot row
            double pivot = matrix[r, c];

            for (int j = c; j < matrix.GetLength(1); j++)
            {
                matrix[r, j] /= pivot;
            }

            // Eliminate pivot column in all other rows
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (i == r) continue;

                double factor = matrix[i, c];

                for (int j = c; j < matrix.GetLength(1); j++)
                {
                    matrix[i, j] -= matrix[r, j] * factor;
                }
            }

            r++;
            c++;
        }

        (double x, double y) FindCoors(string id)
        {
            int index = pointIndices[id];
            int row = 0;
            for (int i = 0; i < matrix.GetLength(0); i++)
            {
                if (matrix[i, index] == 1)
                {
                    row = i;
                    break;
                }
            }

            return (matrix[row, n], matrix[row, n + 1]);
        }

        // Part 1
        var part1 = FindCoors("SHOVEL");

        // Part 2
        var part2 = FindCoors("X");

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }

    string MatrixToString(double[,] matrix)
    {
        string m = "";
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            for (int j = 0; j < matrix.GetLength(1); j++)
            {
                m += matrix[i,j];
                if (j != matrix.GetLength(1)-1)
                {
                    m += " , ";
                }
            }
            m += "\n";
        }
        return m;
    }
}

class Equation
{
    public Dictionary<int, double> Coefficients { get; set; } = [];
    public (double x, double y) RHS { get; set; }

    public void AddCoefficient(int index, double coefficient)
    {
        Coefficients[index] = 
            Coefficients.GetValueOrDefault(index, 0) + coefficient;
    }
}