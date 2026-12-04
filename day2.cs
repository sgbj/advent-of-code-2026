var program = File.ReadAllText("day2.txt");
var waypoints = "roygbv";

int GetDistance(IEnumerable<char> program) =>
    program.Aggregate(0, (d, c) => d + (waypoints.IndexOf(c) - d % waypoints.Length + waypoints.Length - 1) % waypoints.Length + 1);

Console.WriteLine(GetDistance(program));
Console.WriteLine(GetDistance(program.OrderBy(c => (waypoints.Length - waypoints.IndexOf(c)) % waypoints.Length)));
