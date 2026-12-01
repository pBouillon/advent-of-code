namespace _2026.Day01;

public class Solver202601()
    : Solver<int[], long>(year: 2026, day: 01)
{
    public override long PartOne(int[] input)
        => input
            .GroupBy(id => id)
            .OrderByDescending(group => group.Count())
            .Take(3)
            .Aggregate(seed: 1, (product, group) => product * group.Key);

    public override long PartTwo(int[] input)
        => input
            .GroupBy(id => id)
            .OrderBy(group => group.Count())
            .Take(3)
            .Aggregate(seed: 1, (product, group) => product * group.Key);

    public override int[] ParseInput(IEnumerable<string> input)
        => [.. input.Select(int.Parse)];
}

public class SolverTest
    : TestEngine<Solver202601, int[], long>
{
    public override Puzzle PartOne
        => PuzzleBuilder
            .FromInput([
                "57",
                "57",
                "55",
                "57",
                "76",
                "78",
                "57",
                "45",
                "43",
                "78",
                "43",
                "76",
                "43",
                "78",
                "57",
                "45",
                "57",
                "76",
                "43",
                "43",
                "76",
            ])
            .ParsedAs([
                57,
                57,
                55,
                57,
                76,
                78,
                57,
                45,
                43,
                78,
                43,
                76,
                43,
                78,
                57,
                45,
                57,
                76,
                43,
                43,
                76,
            ])
            .ExpectsResult(186_276)
            .WithTheActualSolutionBeing(261_880_080);

    public override Puzzle PartTwo
        => PuzzleBuilder
            .FromParsedInput([
                57,
                57,
                55,
                57,
                76,
                78,
                57,
                45,
                43,
                78,
                43,
                76,
                43,
                78,
                57,
                45,
                57,
                76,
                43,
                43,
                76,
            ])
            .ExpectsResult(193_050)
            .WithTheActualSolutionBeing(80_366_627);
}
