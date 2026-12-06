using System.Runtime.ExceptionServices;
using AdventOfCode.Utils.Graph;
using AdventOfCode.Utils.Matrix;
using AdventOfCode.Utils.Parsing;

namespace _2026.Day06;

public class Solver202606() : Solver<Dictionary<long, long[]>, string>(year: 2026, day: 06)
{
    public override string PartOne(Dictionary<long, long[]> instructionManual)
    {
        // We first initialize all lights we'll need
        var lightOfId = instructionManual
            .SelectMany(kvp => kvp.Value.Concat([kvp.Key]))
            .Distinct()
            .ToDictionary(id => id, id => new Node<long>(id));

        // We connect all the lights to one another as stated in the manual
        foreach (var (id, connectionsIds) in instructionManual)
        {
            foreach (var connectionId in connectionsIds)
            {
                var connectedLight = lightOfId[connectionId];
                lightOfId[id].AddBidirectionalLinkTo(connectedLight);
            }
        }

        // A centered node would be the only one remaining if we peel layer by layer all the
        // outer nodes
        var visited = new HashSet<Node<long>>();

        var remainingLights = lightOfId.Values.ToList();
        while (remainingLights.Count != 1)
        {
            var outerLights = remainingLights.Where(node => node.ConnectsTo.Count <= 2).ToHashSet();

            foreach (var light in outerLights)
            {
                remainingLights.Remove(light);
                remainingLights.ForEach(light.RemoveBidirectionalLinkTo);
            }
        }

        return remainingLights.Single().Value.ToString();
    }

    public override string PartTwo(Dictionary<long, long[]> instructionManual)
    {
        // We first initialize all lights we'll need
        var lightsOfId = instructionManual
            .SelectMany(kvp => kvp.Value.Concat([kvp.Key]))
            .Distinct()
            .ToDictionary(id => id, id => new Node<long>(id));

        // We connect all the lights to one another as stated in the manual
        foreach (var (id, connectionsIds) in instructionManual)
        {
            foreach (var connectionId in connectionsIds)
            {
                var connectedLight = lightsOfId[connectionId];
                lightsOfId[id].AddBidirectionalLinkTo(connectedLight);
            }
        }

        var corners = lightsOfId.Values.Where(light => light.ConnectsTo.Count == 2).ToArray();

        foreach (var firstCorner in corners)
        {
            var distancesFromFirstCorner = firstCorner.DistancesFromThisNode();

            var adjascentCorners = corners
                .Where(corner => corner != firstCorner)
                .OrderBy(corner => distancesFromFirstCorner[corner])
                // There is only two adjascent corners `X` for a given corner `C`:
                // C . . X
                // . . . .
                // . . . .
                // X . . .
                .Take(2);

            foreach (var adjascentCorner in adjascentCorners)
            {
                var distancesFromSecondCorner = adjascentCorner.DistancesFromThisNode();

                var rows = lightsOfId
                    .Values
                    // Rows have the same cumulated distance from both corners:
                    // (1,3) (2,2) (3,1) -> 4
                    // (0,2) (1,1) (2,0) -> 2
                    // (2,4) (3,3) (4,2) -> 6
                    .GroupBy(node =>
                        distancesFromFirstCorner[node] + distancesFromSecondCorner[node]
                    )
                    // Lowest cumulative sum comes first:
                    // (0,2) (2,0) (1,1) -> 2
                    // (2,2) (3,1) (1,3) -> 4
                    // (4,2) (3,3) (2,4) -> 6
                    .OrderBy(group => group.Key)
                    // Rows are ordered with increasing indices:
                    // (0,2) (1,1) (2,0) -> from 0 to 2
                    // (1,3) (2,2) (3,1) -> from 1 to 3
                    // (2,4) (3,3) (4,2) -> from 2 to 4
                    .Select(group =>
                        group.OrderBy(node => distancesFromSecondCorner[node]).ToArray()
                    )
                    .ToArray();

                var airfieldLightingSystem = rows.SelectMany(
                        (row, y) =>
                            row.Select(
                                (light, x) => (Id: light.Value, Position: new Coordinate(x, y))
                            )
                    )
                    .ToDictionary(light => light.Id, light => light.Position);

                // Fixed positions on the manual
                var expectedPositionOfLight1 = new Coordinate(47, 30);
                var expectedPositionOfLight2 = new Coordinate(29, 59);

                var translationToTarget = Vector.Between(
                    from: airfieldLightingSystem[1],
                    to: expectedPositionOfLight1
                );
                var airfieldLightingSystemWithPlacement = airfieldLightingSystem.ToDictionary(
                    kvp => kvp.Key,
                    kvp => translationToTarget.AppliedTo(kvp.Value)
                );

                var isCorrectSymmetry =
                    airfieldLightingSystemWithPlacement[2] == expectedPositionOfLight2;
                if (isCorrectSymmetry)
                {
                    var positionOfLight2026 = airfieldLightingSystemWithPlacement[2026];
                    return $"{positionOfLight2026.X},{positionOfLight2026.Y}";
                }
            }
        }

        return string.Empty;
    }

    public override Dictionary<long, long[]> ParseInput(IEnumerable<string> input) =>
        input.Select(line => line.AsLongArray()).ToDictionary(ids => ids[0], ids => ids[1..]);
}

public sealed record Light(Node<long> Node, Coordinate? Coordinate);

public sealed class SolverTest : TestEngine<Solver202606, Dictionary<long, long[]>, string>
{
    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput(["7-8", "6-9,8", "1-4,6", "5-7,6,2", "9-2,4", "3-1", "8-3"])
            .ParsedAs(
                new Dictionary<long, long[]>
                {
                    { 7, [8] },
                    { 6, [9, 8] },
                    { 1, [4, 6] },
                    { 5, [7, 6, 2] },
                    { 9, [2, 4] },
                    { 3, [1] },
                    { 8, [3] },
                }
            )
            .ExpectsResult("6")
            .WithTheActualSolutionBeing("1125");

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput(
                new Dictionary<long, long[]>
                {
                    { 7, [8] },
                    { 6, [9, 8] },
                    { 1, [4, 6] },
                    { 5, [7, 6, 2] },
                    { 9, [2, 4] },
                    { 3, [1] },
                    { 8, [3] },
                }
            )
            .ExpectsResult("12,22")
            .WithTheActualSolutionBeing("43,57");
}
