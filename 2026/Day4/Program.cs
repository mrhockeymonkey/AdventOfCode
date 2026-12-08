using System.Diagnostics;
using System.Formats.Asn1;
using System.Runtime.ExceptionServices;

// Part 1
Console.WriteLine("Part 1");

var input = File.ReadAllLines("input.txt");

string[] samples = [
    "rgbrgbrgbr",
    "?rv",
    "o??v???y",
    "??bg?v??",
    "??b?????",
    "???"
];


// var c = new GuessableColour();
// Console.WriteLine($"{c.Value}");

// for (int i = 0; i < 30; i++)
// {
//     var carry = c.Increment();
//     Console.WriteLine($"{c.Value}  ({carry})");
// } 

// foreach (var item in Solution.GenerateCandidates("???rbv"))
// {
//     Console.WriteLine(item);
// }
// return;

// var pattern = Solution.Test("?rv");
// Console.WriteLine($"{pattern} ({pattern.Length})");
// return;


Debug.Assert(Solution.FindShortestInstructions(samples[0]).Length == 3);
Debug.Assert(Solution.FindShortestInstructions(samples[1]).Length == 2);
Debug.Assert(Solution.FindShortestInstructions(samples[2]).Length == 5);
Debug.Assert(Solution.FindShortestInstructions(samples[3]).Length == 4);
Debug.Assert(Solution.FindShortestInstructions(samples[4]).Length == 1);
Debug.Assert(Solution.FindShortestInstructions(samples[5]).Length == 1);
Debug.Assert(samples.ToList().Select(Solution.FindShortestInstructions).Sum(i => i.Length) == 16);
Console.WriteLine("Pass!");

var answer = input.ToList().Select(Solution.FindShortestInstructions).Sum(i => i.Length);
Console.WriteLine($"Answer: {answer}");



// Part 2
Console.WriteLine("Part 2");
string[] samples2 = [
    "rro??",
    "?g",
    "?g???",
    "??r?????",
    "??g?",
    "??",
    "yy?v?o",
    "???v",
    "b?g??",
    "?y??v?or",
    "????r?o",
    "??",
    "?????",
    "?r??v?r"
];

var combined = string.Join(string.Empty, input);
Console.WriteLine(combined);
var instructions = Solution.FindShortestInstructions(combined);
Console.WriteLine($"{instructions} ({instructions.Length})");



public static class Solution
{
    /// <summary>
    /// Given the input, loop through guess sizes and evaluate if they would possible
    /// work by swapping ? for real characters until it becomes a conflict
    /// </summary>
    public static string FindShortestInstructions(string input)
    {
        for (int l = 1; l <= input.Length; l++) {
            var repeatingSection = input[..l].ToCharArray();
            var i = 0;
            var possibleMatch = true;
            foreach (var c in input.ToCharArray())
            {
                // which instruction will generate this character
                var targetIndex = i % l;
                var target = repeatingSection[targetIndex];

                switch (target, c)
                {
                    case ('?', '?'):
                    case (not '?', '?'):
                        // when the input char we are looking at is ? we have no information to work on
                        break;
                    case ('?', not '?'):
                        // if we dont know instruction we can base it off of the input char we are looking at
                        repeatingSection[targetIndex] = c;
                        break;
                    default:
                        // if the target doesnt match we know that this pattern doesnt work
                        if (target != c) possibleMatch = false;
                        break;
                }

                if (!possibleMatch) break;
                i++;
            }

            if (possibleMatch) return string.Join(string.Empty,repeatingSection);

        }
        
        throw new Exception("Cannot find repeating pattern!");
    }
    
    /// <summary>
    /// TOO COMPLEX!
    /// for n '?' we have to check 6^n candidates
    /// </summary>
    public static string GetInstructions(string input)
    {
        HashSet<string> cache = new();
        
        // for each candidate find repeating patterns and score
        foreach (ReadOnlySpan<char> candidate in GenerateCandidates(input))
        {
            // start with a guess of size L
            for (int l = 1; l <= candidate.Length; l++)
            {
                // try to prove it wrong and increase L
                var guess = candidate[..l].ToString();
                if (cache.Contains(guess)) continue;
                if (guess.Contains('?')) break;
                //Console.WriteLine($"Checking: {guess}");
                var i = 0;
                var matched = true;
                
                foreach (var c in candidate)
                {
                    if (c != guess[i % l] && c != '?')
                    {
                        matched = false;
                        cache.Add(guess);
                        break;
                    }
                    i++;
                }

                // the first pattern that survives will naturally be the shortest
                if (matched) {
                    return guess.ToString();
                }
            }
        }

        throw new Exception("No patterns found!");
    }

    public static IEnumerable<string> GenerateCandidates(string barcode)
    {
        // lift cars into the colour type
        var colours = barcode.ToCharArray().Select<char, Colour>(c => c switch
        {
            '?' => new GuessableColour(),
            _ => new SetColour(c)
        }).ToArray();

        // if no guessable colours then return early
        if (!colours.Any(c => c is GuessableColour))
        {
            yield return barcode;
            yield break;
        }

        // exit condition is when ALL guessable colours have reached max
        while(!colours.Where(c => c is GuessableColour).All(c => c.Value == GuessableColour.Max))
        {
            foreach (var colour in colours)
            {
                if (colour is SetColour) continue;
                if (colour is GuessableColour guess)
                {
                    var carry = guess.Increment();
                    if (carry) continue;
                }
                break;
            }

            yield return string.Join(string.Empty, colours.Select(c => c.Value));
             
        }
    }
}

public abstract record Colour
{
    public abstract char Value {get;}
}

public record SetColour(char Colour) : Colour
{
    public override char Value => Colour;
}
public record GuessableColour() : Colour
{
    private static char[] _colours = ['r', 'o', 'y', 'g', 'b', 'v' ];
    private int _index = -1;

    public override char Value => _index == -1 ? '?' : _colours[_index];
    public static char Max => _colours[^1];

    public bool Increment()
    {
        if (_index == -1)
        {
            _index++;
            return false;
        }

        _index++;
        if (_index % _colours.Length == 0)
        {
          _index = 0;
          return true;  
        } 
        return false; 
    }
}

