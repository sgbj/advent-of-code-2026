var keys = File.ReadAllLines("day1.txt")
    .CountBy(int.Parse)
    .OrderByDescending(kv => kv.Value)
    .Select(kv => kv.Key);

Console.WriteLine(keys.Take(3).Aggregate((a, b) => a * b));
Console.WriteLine(keys.TakeLast(3).Aggregate((a, b) => a * b));
