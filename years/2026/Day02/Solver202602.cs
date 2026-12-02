namespace _2026.Day02;

public class Solver202602() : Solver<Program, long>(year: 2026, day: 02)
{
    public override long PartOne(Program input)
    {
        var (distance, _) = Program.Traverse(startingPoint: Waypoint.Red, input.Instructions);
        return distance;
    }

    public override long PartTwo(Program input)
    {
        var rearranged = Program.Rearrange(from: Waypoint.Red, input.Instructions);
        var (distance, _) = Program.Traverse(startingPoint: Waypoint.Red, instructions: rearranged);
        return distance;
    }

    public override Program ParseInput(IEnumerable<string> input) =>
        new() { Instructions = [.. input.First()] };
}

public static class Waypoint
{
    public static readonly char Blue = 'b';
    public static readonly char Green = 'g';
    public static readonly char Orange = 'o';
    public static readonly char Red = 'r';
    public static readonly char Violet = 'v';
    public static readonly char Yellow = 'y';
}

public class Program
{
    public required char[] Instructions { get; init; }
    private const string Pattern = "roygbv";

    public static int TravelDistance(char from, char to)
    {
        var shouldPerformFoolLoop = from == to;
        if (shouldPerformFoolLoop)
        {
            return Pattern.Length;
        }

        var fromIndex = Pattern.IndexOf(from);
        var toIndex = Pattern.IndexOf(to);

        var shouldLoopAround = fromIndex > toIndex;

        return shouldLoopAround ? Pattern.Length - fromIndex + toIndex : toIndex - fromIndex;
    }

    public static (long Distance, char FinalPosition) Traverse(
        char startingPoint,
        char[] instructions
    )
    {
        var currentPoint = startingPoint;
        long distance = 0;

        foreach (var nextWaypoint in instructions)
        {
            distance += TravelDistance(currentPoint, nextWaypoint);
            currentPoint = nextWaypoint;
        }

        return (distance, currentPoint);
    }

    public static char[] Rearrange(char from, char[] instructions)
    {
        var availableInstructions = instructions
            .GroupBy(i => i)
            .ToDictionary(g => g.Key, g => g.Count());

        var lookup = Pattern
            .ToDictionary(
                waypoint => waypoint,
                waypoint => TravelDistance(from: from, to: waypoint)
            )
            .OrderByDescending(@char => @char.Value)
            .Select(@char => @char.Key);

        return [.. lookup.Aggregate(seed: string.Empty, (rearranged, next) =>
            {
                _ = availableInstructions.TryGetValue(next, out var count);
                return rearranged + new string(next, count);
            })];
    }
}

public class SolverTest : TestEngine<Solver202602, Program, long>
{
    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput(["obbvb"])
            .ParsedAs(
                new Program
                {
                    Instructions =
                    [
                        Waypoint.Orange,
                        Waypoint.Blue,
                        Waypoint.Blue,
                        Waypoint.Violet,
                        Waypoint.Blue,
                    ],
                }
            )
            .ExpectsResult(16)
            .WithTheActualSolutionBeing(3368);

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput(
                new Program
                {
                    Instructions =
                    [
                        Waypoint.Red,
                        Waypoint.Yellow,
                        Waypoint.Blue,
                        Waypoint.Red,
                        Waypoint.Yellow,
                        Waypoint.Blue,
                    ],
                }
            )
            .ExpectsResult(32)
            .WithTheActualSolutionBeing(5629);
}
