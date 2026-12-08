// See https://aka.ms/new-console-template for more information
using System.Net;

Console.WriteLine("Hello, World!");

var input = File.ReadAllText("input.txt");

var part1 = Solution.Part1(input);
Console.WriteLine($"Part 1: {part1}");


var part2 = Solution.Part2(input);
Console.WriteLine($"Part 2: {part2}");



public class Solution
{
    // for every tree '#' find the next tree on that row at distance 'd'.
    // then check for trees at that same distance down
    public static int Part1(string input)
    {
        var trees = Parser.ParseTrees(input).ToList();

        List<TopEdge> edges = trees.SelectMany(currentTree => FindStraightEdges(currentTree, trees)).ToList();


        var squares = edges.Where(edge =>
        {
            return 
                trees.Contains(new Tree(edge.tree.x, edge.tree.y + edge.dx)) &&
                trees.Contains(new Tree(edge.tree.x + edge.dx, edge.tree.y + edge.dx));
                
        });

        return squares.Count();
        
    }

    public static int Part2(string input)
    {
        var trees = Parser.ParseTrees(input).ToList();
        List<TopEdge> edges = trees.SelectMany(currentTree => FindEdges(currentTree, trees)).ToList();

        edges.ForEach(Console.WriteLine);

        var squares = edges.Where(edge =>
            trees.Contains(new Tree(edge.tree.x - edge.dy, edge.tree.y + edge.dx)) && // bottom left
            trees.Contains(new Tree(edge.tree.x + edge.dx - edge.dy, edge.tree.y + edge.dx + edge.dy)) // bottom right      
        );

        return squares.Count();
    }

    static IEnumerable<TopEdge> FindStraightEdges(Tree targetTree, IEnumerable<Tree> allTrees) => allTrees
        .Where(t => t.x > targetTree.x && t.y == targetTree.y)
        .Select(rhs => new TopEdge(targetTree, rhs.x - targetTree.x, 0));

    static IEnumerable<TopEdge> FindEdges(Tree targetTree, IEnumerable<Tree> allTrees) => allTrees
        .Where(t => t.x > targetTree.x && t.y >= targetTree.y)
        .Select(rhs => new TopEdge(targetTree, rhs.x - targetTree.x, rhs.y - targetTree.y));
}


public record Tree(int x, int y);
public record TopEdge(Tree tree, int dx, int dy);

public static class Parser
{
    public static IEnumerable<Tree> ParseTrees(string input)
    {
        var x = 0;
        var y = 0;
        foreach (var line in input.Split(Environment.NewLine))
        {
            foreach (var c in line.ToCharArray())
            {
                if (c == '#') yield return new Tree(x, y);
                y++;
            }
            x++;
            y = 0;
        }
    }
}