using AdventOfCode.Utils.Matrix;
using AdventOfCode.Utils.Parsing;

namespace _2026.Day07;

public class Solver202607() : Solver<Instruction[], string>(year: 2026, day: 07)
{
    public override string PartOne(Instruction[] instructions)
    {
        var instructionsFor = new Dictionary<string, List<Instruction>>();
        var positionOf = new Dictionary<string, Coordinate?>();

        foreach (var instruction in instructions)
        {
            var currentPoint = instruction.ForPoint;

            // Create any new point we don't know of
            var isKnownPoint = positionOf.ContainsKey(currentPoint);
            if (!isKnownPoint)
            {
                instructionsFor[currentPoint] = [];
                positionOf[currentPoint] = null;
            }

            // If we already have that point's location, there is no need to stack instructions
            if (positionOf[currentPoint] is not null)
            {
                continue;
            }

            // If we can resolve the point position right away, we're doing so
            if (instruction is PointLocation location)
            {
                positionOf[currentPoint] = location.Location;
                continue;
            }

            // Otherwise, we add the current instruction to the others
            instructionsFor[currentPoint].Add(instruction);
        }

        var currentlyExploredPoints = new HashSet<string>();
        Coordinate? TryGetCoordinateOf(string point)
        {
            // An instruction might point out to a non-existing point
            if (!positionOf.TryGetValue(point, out var known))
            {
                return null;
            }

            // If we already know that point we can stop there
            if (known.HasValue)
            {
                return known;
            }

            // If we are trying to compute inter-dependant points, we short circuit it here
            // We do not set the memoized value, as another set of instruction might resolve it later
            if (currentlyExploredPoints.Contains(point))
            {
                return null;
            }

            // We mark that we are computing the current point's location
            currentlyExploredPoints.Add(point);

            var currentPointPosition = default(Coordinate?);
            foreach (var instruction in instructionsFor[point])
            {
                if (instruction is Translation translation)
                {
                    var targetCoordinates = TryGetCoordinateOf(translation.TargetPoint);
                    currentPointPosition = targetCoordinates.HasValue
                        ? translation.TranslateBy.AppliedTo(targetCoordinates.Value)
                        : null;
                }
                else if (instruction is Midway midway)
                {
                    var pointOneCoordinate = TryGetCoordinateOf(midway.PointOne);
                    var pointTwoCoordinate = TryGetCoordinateOf(midway.PointTwo);

                    currentPointPosition =
                        pointOneCoordinate.HasValue && pointTwoCoordinate.HasValue
                            ? new Coordinate(
                                X: (pointOneCoordinate.Value.X + pointTwoCoordinate.Value.X) / 2,
                                Y: (pointOneCoordinate.Value.Y + pointTwoCoordinate.Value.Y) / 2
                            )
                            : null;
                }

                // We continue to process the results until we find a satisfying one
                if (currentPointPosition is null)
                {
                    continue;
                }

                // Otherwise, we can stop here as we have found the result
                break;
            }

            // The point has been located, we can remove it from the path
            currentlyExploredPoints.Remove(point);

            // We save that computation if we successfully resolved the point's location
            if (currentPointPosition is not null)
            {
                positionOf[point] = currentPointPosition;
            }

            return currentPointPosition;
        }

        var shovelCoordinates = TryGetCoordinateOf("SHOVEL");
        return $"{shovelCoordinates?.X},{shovelCoordinates?.Y}";
    }

    public override string PartTwo(Instruction[] input) => default;

    public override Instruction[] ParseInput(IEnumerable<string> input) =>
        [
            .. input.Select(line =>
            {
                var points = line.Split(' ').Where(segment => segment.All(char.IsUpper)).ToArray();
                var coordinates = line.AsLongArray();

                return (Instruction)(
                    line switch
                    {
                        // X is at 123,456
                        _ when line.Contains("at") => new PointLocation(
                            points[0],
                            new Coordinate(coordinates[0], coordinates[1])
                        ),

                        // Y is -2,+8 from X
                        _ when line.Contains("from") => new Translation(
                            points[0],
                            new Vector(coordinates[0], coordinates[1]),
                            points[1]
                        ),

                        // Z is between X and Y
                        _ when line.Contains("between") => new Midway(
                            points[0],
                            points[1],
                            points[2]
                        ),

                        _ => throw new Exception($"Unknown instruction '{line}'"),
                    }
                );
            }),
        ];
}

public abstract record Instruction(string ForPoint);

public sealed record PointLocation(string ForPoint, Coordinate Location) : Instruction(ForPoint);

public sealed record Translation(string ForPoint, Vector TranslateBy, string TargetPoint)
    : Instruction(ForPoint);

public sealed record Midway(string ForPoint, string PointOne, string PointTwo)
    : Instruction(ForPoint);

public sealed class SolverTest : TestEngine<Solver202607, Instruction[], string>
{
    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput([
                "A is at 10606,13707",
                "B is +17,-161 from A",
                "C is -91,+60 from D",
                "E is at 10379,13888",
                "G is +0,-0 from H",
                "SHOVEL is between F and C",
                "F is at 9960,13817",
                "D is between E and B",
            ])
            .ParsedAs([
                new PointLocation("A", new Coordinate(10606, 13707)),
                new Translation("B", new Vector(+17, -161), "A"),
                new Translation("C", new Vector(-91, +60), "D"),
                new PointLocation("E", new Coordinate(10379, 13888)),
                new Translation("G", new Vector(0, 0), "H"),
                new Midway("SHOVEL", "F", "C"),
                new PointLocation("F", new Coordinate(9960, 13817)),
                new Midway("D", "E", "B"),
            ])
            .ExpectsResult("10185,13797")
            .WithTheActualSolutionBeing("15684,14878");

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput([])
            .ExpectsResult(default)
            .WithTheActualSolutionBeing(default);
}
