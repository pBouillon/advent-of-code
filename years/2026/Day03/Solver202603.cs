using AdventOfCode.Utils.Comparer;
using AdventOfCode.Utils.Matrix;

namespace _2026.Day03;

public class Solver202603() : Solver<Forest, long>(year: 2026, day: 03)
{
    public override long PartOne(Forest forest) =>
        forest.TreeCoordintates.Sum(tree =>
            forest
                .TreeCoordintates.Where(other => other.Y == tree.Y && other.X > tree.X)
                .Select(other => Forest.BottomSquareFrom(tree, other))
                .Count(square => square.All(forest.HasTreeAt))
        );

    public override long PartTwo(Forest forest)
    {
        var explored = new HashSet<Coordinate>();
        var allSquares = new HashSet<Coordinate[]>(new ArrayEqualityComparer<Coordinate>());
        foreach (var p1 in forest.TreeCoordintates)
        {
            var candidates = forest
                .TreeCoordintates.Where(other => other != p1 && !explored.Contains(other))
                .ToList();

            var squaresFromP1 = candidates
                .SelectMany(p2 => RegularShapesStartingFrom([p1, p2]))
                .Select(shape =>
                    shape
                        .OrderBy(coordinate => coordinate.X)
                        .ThenBy(coordinate => coordinate.Y)
                        .ToArray()
                );

            foreach (var square in squaresFromP1)
            {
                allSquares.Add(square);
            }

            explored.Add(p1);
        }

        return allSquares.Count;

        IEnumerable<Coordinate[]> RegularShapesStartingFrom(Coordinate[] currentShape)
        {
            var hasReachedRequiredNumberOfEdges = currentShape.Length == 4;
            if (hasReachedRequiredNumberOfEdges)
            {
                var isRegularShape =
                    currentShape[0].SquaredDistanceTo(currentShape[3])
                    == currentShape[0].SquaredDistanceTo(currentShape[1]);
                if (!isRegularShape)
                    return [];

                var areDiagonalEquals =
                    currentShape[0].SquaredDistanceTo(currentShape[2])
                    == currentShape[1].SquaredDistanceTo(currentShape[3]);
                if (!areDiagonalEquals)
                    return [];

                return [currentShape];
            }

            return forest
                .TreeCoordintates.Where(p =>
                    !currentShape.Contains(p)
                    && p.SquaredDistanceTo(currentShape[^1])
                        == currentShape[0].SquaredDistanceTo(currentShape[1])
                )
                .SelectMany(p3 => RegularShapesStartingFrom([.. currentShape, p3]));
        }
    }

    public override Forest ParseInput(IEnumerable<string> input)
    {
        var map = input.ParseMatrix().Where(cell => cell.Value == '#');
        return new Forest([.. map.Select(cell => cell.Key)]);
    }

    public static IEnumerable<Coordinate[]> GetCombinations(IList<Coordinate> collection) =>
        collection.Count == 0
            ? []
            : collection.SelectMany(coordinate =>
                GetCombinations([.. collection.Where(c => c != coordinate), coordinate])
            );
}

public sealed record Forest(HashSet<Coordinate> TreeCoordintates)
{
    public long Width => TreeCoordintates.Max(tree => tree.X) + 1;
    public long Height => TreeCoordintates.Max(tree => tree.Y) + 1;

    public bool HasTreeAt(Coordinate coordinate) => TreeCoordintates.Contains(coordinate);

    public static Coordinate[] BottomSquareFrom(Coordinate topLeft, Coordinate topRight)
    {
        var span = topRight.X - topLeft.X;
        return
        [
            topLeft,
            topRight,
            topLeft with
            {
                Y = topLeft.Y + span,
            },
            topRight with
            {
                Y = topRight.Y + span,
            },
        ];
    }
}

public class SolverTest : TestEngine<Solver202603, Forest, long>
{
    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput([".##..", ".##.#", ".....", "#.##.", "..##."])
            .ParsedAs(
                new Forest([
                    new Coordinate(1, 0),
                    new Coordinate(2, 0),
                    new Coordinate(1, 1),
                    new Coordinate(2, 1),
                    new Coordinate(4, 1),
                    new Coordinate(0, 3),
                    new Coordinate(2, 3),
                    new Coordinate(3, 3),
                    new Coordinate(2, 4),
                    new Coordinate(3, 4),
                ])
            )
            .ExpectsResult(2)
            .WithTheActualSolutionBeing(402);

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput(
                new Solver202603().ParseInput([
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                    "#######",
                ])
            )
            .ExpectsResult(196)
            .WithTheActualSolutionBeing(1929);
}
