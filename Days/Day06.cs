//Day 06

using System.Collections;

namespace AdventOfCode2026.Days;

// 7-8
// 6-9,8
// 1-4,6
// 5-7,6,2
// 9-2,4
// 3-1
// 8-3

// 4--9--2
// |  |  |
// 1--6--5
// |  |  |
// 3--8--7

public class Day06 : IDay
{
    public void Solve(string input)
    {
        Console.WriteLine("Day 06");

        string[] lines = input.Split('\n');
        Dictionary<int,HashSet<int>> connections = [];

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            int id = Int32.Parse(line.Substring(0,line.IndexOf('-')));
            string[] connected = line.Substring(line.IndexOf('-') + 1).Split(',');
            if (!connections.ContainsKey(id)) connections[id] = new();
            for (int j = 0; j < connected.Length; j++)
            {
                int otherId = Int32.Parse(connected[j]);
                connections[id].Add(otherId);

                if (!connections.ContainsKey(otherId)) connections[otherId] = new();
                connections[otherId].Add(id);
            }
        }
        
        // BFS
        var corners = connections
            .Where(x => x.Value.Count == 2)
            .Select(x => x.Key)
            .ToList();

        var distances = corners
            .Select(corner => BFS(connections, corner))
            .ToList();

        // Find the node(s) with the smallest maximum distance
        var center = connections.Keys
            .Select(id => new
            {
                Id = id,
                MaxDistance = distances.Max(d => d[id])
            })
            .OrderBy(x => x.MaxDistance)
            .ToList();


        // Part 1
        var part1 = center[0].Id;

// The light with ID 1 goes at coordinates 47,30.
// The light with ID 2 goes at coordinates 29,59.
// The light with ID 3 goes at coordinates 56,35.

        // Distance between 1 and 2 -18 + 29 = 11, and between 1 and 3 9 + 5 = 14
        int origin = distances.FindIndex(d => d[2] - d[1] == 11 && d[3] - d[1] == 14);
        // For the bottom-right corner it's 18 + 29 = 47 and -9 + 5 = -4
        int right = distances.FindIndex(d => d[2] - d[1] == 47 && d[3] - d[1] == -4);

        Console.WriteLine(origin);
        Console.WriteLine(right);

        // Calculate distance differences relative to light 1
        int dA = distances[origin][2026] - distances[origin][1];
        int dB = distances[right][2026] - distances[right][1];

        // Calculate relative coordinates
        int dx = (dA - dB) / 2;
        int dy = (dA + dB) / 2;

        // Translate to absolute coordinates
        int x = 47 + dx;
        int y = 30 + dy;

        // Part 2
        var part2 = $"{x},{y}";

        Console.WriteLine($"Part 1: {part1}");
        Console.WriteLine($"Part 2: {part2}");
    }

    private Dictionary<int, int> BFS(Dictionary<int, HashSet<int>> connections, int start)
    {
        Dictionary<int, int> distances = new()
        {
            [start] = 0
        };

        Queue<int> queue = new();
        queue.Enqueue(start);

        while (queue.Count > 0)
        {
            int currentId = queue.Dequeue();
            int dist = distances[currentId];
            foreach(int neighbour in connections[currentId])
            {
                if (!distances.ContainsKey(neighbour))
                {
                    queue.Enqueue(neighbour);
                    distances.Add(neighbour, dist + 1);
                }
            }
        }
        return distances;
    }
} 