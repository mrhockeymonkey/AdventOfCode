
var input = File.ReadAllLines("input.txt").Select(x => int.Parse(x));
var idDict = new Dictionary<int, int>();

foreach (var item in input)
{
    if (idDict.ContainsKey(item))
    {
        idDict[item]++;
    }
    else
    {
        idDict[item] = 1;
    }
}

var sorted = idDict.OrderByDescending(pair => pair.Value).ToList();
var answer1 = sorted[0].Key * sorted[1].Key * sorted[2].Key;
Console.WriteLine(answer1);

var answer2 = sorted.TakeLast(3).Aggregate(1, (acc, pair) => acc * pair.Key);
Console.WriteLine(answer2);