namespace Day3.Tests;

public class SolutionTests
{
    [Test]
    [MethodDataSource(nameof(Part1Samples))]
    public async Task GivenPart1Sample_SolutionReturnsAnswer(string input, int answer)
    {
        var result = Solution.Part1(input);
        await Assert.That(result).IsEqualTo(answer);
    }

    [Test]
    [MethodDataSource(nameof(Part2Samples))]
    public async Task GivenPart2Sample_SolutionReturnsAnswer(string input, int answer)
    {
        var result = Solution.Part2(input);
        await Assert.That(result).IsEqualTo(answer);
    }

    public static IEnumerable<(string, int)> Part1Samples()
    {
        yield return ("""
#...#
.....
.....
.....
#...#
""", 1);
        yield return ("""
.#..#
.....
.....
.#..#
.....
""", 1);
        yield return ("""
.....
.....
.##..
.##..
.....
""", 1);
        yield return ("""
#.###
.##.#
##.##
.#.#.
.##.#
""", 1);
        yield return ("""
#..#
.##.
.##.
#..#
""", 2);
        yield return ("""
#...#
.....
..#.#
.....
#.#.#
""", 2);
        yield return ("""
#...#..
.......
..#...#
.......
#...#..
.......
..#...#
""", 2);
        yield return ("""
.##..
.##.#
.....
#.##.
..##.
""", 2);
        yield return ("""
#.#.#
.....
#.#.#
.....
#.#.#
""", 5);
        yield return ("""
#####
#####
#####
#####
#####
""", 30);

    }

public static IEnumerable<(string, int)> Part2Samples()
    {
        yield return ("""
#...#
.....
.....
.....
#...#
""", 1);
        yield return ("""
.#...
....#
.....
#....
...#.
""", 1);
        yield return ("""
..#..
.....
#...#
.....
..#..
""", 1);
        yield return ("""
....#..
.......
#......
.......
......#
.......
..#....
""", 1);
        yield return ("""
#..#..#
.......
.......
#..#..#
.......
.......
#..#..#
""", 6);
        yield return ("""
..#....
....#..
.#....#
...#...
#....#.
..#....
....#..
""", 6);
        yield return ("""
#.###
.##.#
##.##
.#.#.
.##.#
""", 5);
        yield return ("""
#######
#######
#######
#######
#######
#######
#######
""", 196);
    }
    
}
