var trees = File.ReadAllLines("day3.txt")
    .SelectMany((line, y) => line.Index().Where(t => t.Item == '#').Select(t => (x: t.Index, y)))
    .ToHashSet();

int CountSquares(bool rotated) =>
    (from p in trees
     from q in trees
     where p != q
     let dx = q.x - p.x
     let dy = q.y - p.y
     where rotated || dx == 0 || dy == 0
     where trees.Contains((p.x - dy, p.y + dx)) && trees.Contains((q.x - dy, q.y + dx))
     select p).Count() / 4;

Console.WriteLine(CountSquares(false));
Console.WriteLine(CountSquares(true));
