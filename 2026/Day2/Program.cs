// See https://aka.ms/new-console-template for more information
using Day2;

// Part 1
List<(ProgramRuntime, int)> samples = [
    (new ProgramRuntime("obbvb"), 16),
    (new ProgramRuntime("roygbv"), 11),
    (new ProgramRuntime("vbgyor"), 30),
    (new ProgramRuntime("vvvvvv"), 35)
];

foreach (var sample in samples)
{
    var distance = sample.Item1.Run();
    Console.WriteLine($"Expected {sample.Item2}, got {distance}");
}

var input = File.ReadAllText("input.txt");
var answer = new ProgramRuntime(input).Run();
Console.WriteLine($"Answer: {answer}");

// Part 2
List<(string, int)> samples2 = [
    ("rybryb", 32),
    ("vrvbvg", 33),
    ("groovyyoyo", 55),
    ("roygbvroygbvroygbv", 103)
];

foreach (var sample in samples2)
{
    var optimized = ProgramOptimizer.Optimize(sample.Item1);
    var distance = new ProgramRuntime(optimized).Run();
    Console.WriteLine($"{sample.Item1} -> {string.Concat(optimized)} -> {distance}/{sample.Item2}");
}

var answer2 = new ProgramRuntime(ProgramOptimizer.Optimize(input)).Run();
Console.WriteLine($"Answer: {answer2}");




/// <summary>
/// Given a program, rearrange the instructions to maximise distance
/// </summary>
public class ProgramOptimizer
{
    
    public static IEnumerable<char> Optimize(IEnumerable<char> program)
    {
        var counts = program.GroupBy(i => i).ToDictionary(g => g.Key, g => g.Count());
        var start = new Red(); // TODO an assumption
        Waypoint current = new Red();

        do
        {
            var count = counts.GetValueOrDefault(current.Value);
            for (int i = 0; i < count; i++)
            {
                yield return current.Value; 
            }
            current = current.Previous();
        }
        while (current != start);
    }
}


public class ProgramRuntime
{
    private Waypoint _currentWaypoint;
    private IEnumerable<char> _program;
    private int _distanceTravelled;


    public ProgramRuntime(IEnumerable<char> program)
    {
        _currentWaypoint = new Red();
        _program = program;
        _distanceTravelled = 0;
    }

    public int Run()
    {
        foreach (var instruction in _program)
        {
            var target = Waypoint.From(instruction);

            if (_currentWaypoint == target) AdvanceOne();

            while (_currentWaypoint != target) AdvanceOne();
        }

        return _distanceTravelled;
    }

    private void AdvanceOne()
    {
        _currentWaypoint = _currentWaypoint.Next();
        _distanceTravelled++;
    }
}


