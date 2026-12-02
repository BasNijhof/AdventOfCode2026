using AdventOfCode_2026.Days;

if (args.Length == 0 ||
    !int.TryParse(args[0], out int day) ||
    day < 1 || day > 12)
{
    Console.WriteLine("Usage: dotnet run -- <day>");
    return;
}

string className = $"Day{day:D2}";

Type? dayType = typeof(IDay).Assembly
    .GetTypes()
    .FirstOrDefault(t => t.Name == className);

if (dayType == null ||
    Activator.CreateInstance(dayType) is not IDay solver)
{
    Console.WriteLine($"{className} has not been implementer yet.");
    return;
}

string inputPath = Path.Combine(
    AppContext.BaseDirectory,
    "Inputs",
    $"{className}.txt");

if (!File.Exists(inputPath))
{
    Console.WriteLine($"Input file not found: {inputPath}");
    return;
}

string input = File.ReadAllText(inputPath);

solver.Solve(input);