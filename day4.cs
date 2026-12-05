var barcodes = File.ReadAllLines("day4.txt");

int GetMinimumInstructions(string barcode) =>
    Enumerable.Range(1, barcode.Length).First(i =>
        barcode.Index()
            .Where(c => c.Item != '?')
            .GroupBy(c => c.Index % i, c => c.Item)
            .All(g => g.Distinct().Count() == 1));

Console.WriteLine(barcodes.Sum(GetMinimumInstructions));
Console.WriteLine(GetMinimumInstructions(string.Concat(barcodes)));
