var buttons = File.ReadAllText("day5.txt").Trim()[1..^1].Split("] [");

int Press(int value, string button)
{
    var result = button switch
    {
        ['*', .. var a] => value * int.Parse(a),
        ['/', .. var a] => value / int.Parse(a),
        [var a, '-', '>', var b] => int.Parse($"{value}".Replace(a, b)),
        "oct" => int.Parse(Convert.ToString(value, 8)),
        "bksp" => value / 10,
        _ => int.Parse($"{value}{button}"),
    };
    return result < 10000 ? result : value;
}

HashSet<int> GetNextScreens(IEnumerable<int> values) => [.. values.SelectMany(_ => buttons, Press)];

HashSet<int> GetAllScreens(HashSet<int> values)
{
    var next = GetNextScreens(values);
    return values.IsSupersetOf(next) ? values : GetAllScreens(next);
}

Console.WriteLine(GetNextScreens(GetNextScreens(GetNextScreens([0]))).Sum());
Console.WriteLine(GetAllScreens([0]).Sum());
