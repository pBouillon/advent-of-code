using AdventOfCode.Utils.Parsing;

namespace _2026.Day05;

public class Solver202605() : Solver<FancyMicrowaveButton[], long>(year: 2026, day: 05)
{
    public override long PartOne(FancyMicrowaveButton[] instructions)
    {
        return ComputePath(currentInstructions: [], maxLength: 3)
            .GroupBy(PushInOrder)
            .Sum(group => group.Key);

        IEnumerable<FancyMicrowaveButton[]> ComputePath(
            FancyMicrowaveButton[] currentInstructions,
            long maxLength
        )
        {
            yield return currentInstructions;

            if (currentInstructions.Length == maxLength)
            {
                yield break;
            }

            foreach (var instruction in instructions)
            {
                foreach (var path in ComputePath([.. currentInstructions, instruction], 3))
                {
                    yield return path;
                }
            }
        }
    }

    public override long PartTwo(FancyMicrowaveButton[] instructions)
    {
        var pathsToExplore = new Stack<FancyMicrowaveButton[]>();
        pathsToExplore.Push([]);

        var possibleDigits = new HashSet<long>();

        while (pathsToExplore.Count > 0)
        {
            var instructionsSequence = pathsToExplore.Pop();
            var result = PushInOrder(instructionsSequence);

            var isKnownResult = possibleDigits.Contains(result);
            if (isKnownResult)
                continue;

            possibleDigits.Add(result);
            instructions
                .Select(instruction => instructionsSequence.Concat([instruction]).ToArray())
                .ToList()
                .ForEach(pathsToExplore.Push);
        }

        return possibleDigits.Sum();
    }

    public override FancyMicrowaveButton[] ParseInput(IEnumerable<string> input) =>
        [
            .. input
                .First()
                .Replace("[", string.Empty)
                .Replace("]", string.Empty)
                .Split(" ")
                .Select(button => (Label: button, Numbers: button.AsLongArray()))
                .Select(button =>
                    (FancyMicrowaveButton)(
                        button switch
                        {
                            // [oct]
                            { Label: "oct" } => new OctalConvertingButton(),
                            // [bksp]
                            { Label: "bksp" } => new RemovingLastDigitButton(),
                            // [*A]
                            { } when button.Label[0] == '*' => new MultiplyingButton(
                                button.Numbers[0]
                            ),
                            // [/A]
                            { } when button.Label[0] == '/' => new DividingButton(
                                button.Numbers[0]
                            ),
                            // [A->B]
                            { Numbers.Length: 2 } => new ReplacingButton(
                                button.Numbers[0],
                                button.Numbers[1]
                            ),
                            // [A]
                            { Numbers.Length: 1 } => new AppendingButton(button.Numbers[0]),
                            _ => throw new Exception($"Unknown button [{button.Label}]"),
                        }
                    )
                ),
        ];

    private static long PushInOrder(FancyMicrowaveButton[] sequence) =>
        sequence.Aggregate(seed: 0L, (displayed, instruction) => instruction.Push(displayed));
}

public abstract class FancyMicrowaveButton
{
    public long Push(long displayedValue)
    {
        var afterPush = Transform(displayedValue);
        return afterPush > 9999 ? displayedValue : afterPush;
    }

    protected abstract long Transform(long displayedValue);
}

public sealed class AppendingButton(long number) : FancyMicrowaveButton
{
    private long Exponent { get; init; } = (long)Math.Pow(10, number.ToString().Length);

    protected override long Transform(long displayedValue) => displayedValue * Exponent + number;
}

public sealed class MultiplyingButton(long number) : FancyMicrowaveButton
{
    protected override long Transform(long displayedValue) => displayedValue * number;
}

public sealed class DividingButton(long number) : FancyMicrowaveButton
{
    protected override long Transform(long displayedValue) => displayedValue / number;
}

public sealed class ReplacingButton(long toReplace, long replaceBy) : FancyMicrowaveButton
{
    protected override long Transform(long displayedValue)
    {
        var replaced = displayedValue
            .ToString()
            .Replace(toReplace.ToString(), replaceBy.ToString());

        return long.Parse(replaced);
    }
}

public sealed class OctalConvertingButton() : FancyMicrowaveButton
{
    protected override long Transform(long displayedValue)
    {
        var converted = Convert.ToString(displayedValue, toBase: 8);
        return long.Parse(converted);
    }
}

public sealed class RemovingLastDigitButton : FancyMicrowaveButton
{
    protected override long Transform(long displayedValue) => displayedValue / 10;
}

public sealed class SolverTest : TestEngine<Solver202605, FancyMicrowaveButton[], long>
{
    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput(["[9] [*9] [/2] [1->9] [oct] [bksp]"])
            .ParsedAs([
                new AppendingButton(9),
                new MultiplyingButton(9),
                new DividingButton(2),
                new ReplacingButton(1, 9),
                new OctalConvertingButton(),
                new RemovingLastDigitButton(),
            ])
            .ExpectsResult(4268)
            .WithTheActualSolutionBeing(18957);

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput([
                new AppendingButton(9),
                new MultiplyingButton(9),
                new DividingButton(2),
                new ReplacingButton(1, 9),
                new OctalConvertingButton(),
                new RemovingLastDigitButton(),
            ])
            .ExpectsResult(35332647)
            .WithTheActualSolutionBeing(40767683);
}
