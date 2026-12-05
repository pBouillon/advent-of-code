using Shouldly;
using Xunit;

namespace _2026.Day04;

public class Solver202604() : Solver<Barcode[], long>(year: 2026, day: 04)
{
    public override long PartOne(Barcode[] barcodes) =>
        barcodes.Aggregate(seed: 0, (count, barcode) =>
            count + barcode.GetShortestDecodedSequence().Length
        );

    public override long PartTwo(Barcode[] barcodes)
    {
        var masterCode = barcodes.Aggregate(seed: string.Empty, (code, barcode) =>
            code + barcode.Code
        );
        return new Barcode(masterCode).GetShortestDecodedSequence().Length;
    }

    public override Barcode[] ParseInput(IEnumerable<string> input) =>
        [.. input.Select(code => new Barcode(code))];
}

public sealed record Barcode(string Code)
{
    public string GetShortestDecodedSequence()
    {
        return Enumerable
            .Range(1, Code.Length)
            .Select(chunkSize => DecodedFrom(Code.Chunk(chunkSize)))
            .Where(decoded => decoded is not null)
            .MinBy(sequence => sequence!.Length)!;

        static string? DecodedFrom(IEnumerable<char[]> chunks)
        {
            var chunkSize = chunks.First().Length;
            var decoded = Enumerable.Repeat('?', chunkSize).ToArray();

            foreach (var chunk in chunks)
            {
                for (var i = 0; i < chunk.Length; ++i)
                {
                    var canChunkHelpDecoding = chunk[i] != '?';
                    if (!canChunkHelpDecoding)
                    {
                        continue;
                    }

                    var isNotYetDecoded = decoded[i] == '?';
                    if (isNotYetDecoded)
                    {
                        decoded[i] = chunk[i];
                        continue;
                    }

                    var isConflicting = decoded[i] != chunk[i];
                    if (isConflicting)
                    {
                        return null;
                    }
                }
            }

            return new string(decoded);
        }
    }
}

public class SolverTest : TestEngine<Solver202604, Barcode[], long>
{
    [Theory]
    [InlineData(["rgbrgbrgbr", "rgb"])]
    [InlineData(["??bg?v??", "?vbg"])]
    [InlineData(["??b?????", "b"])]
    public void DecodedShouldFillTheSequenceGaps(string code, string decoded)
    {
        new Barcode(code).GetShortestDecodedSequence().ShouldBe(decoded);
    }

    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput(["rgbrgbrgbr", "?rv", "o??v???y", "??bg?v??", "??b?????", "???"])
            .ParsedAs([
                new Barcode("rgbrgbrgbr"),
                new Barcode("?rv"),
                new Barcode("o??v???y"),
                new Barcode("??bg?v??"),
                new Barcode("??b?????"),
                new Barcode("???"),
            ])
            .ExpectsResult(16)
            .WithTheActualSolutionBeing(8139);

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput([
                new Barcode(
                    "rro???g?g?????r???????g???yy?v?o???vb?g???y??v?or????r?o????????r??v?r"
                ),
            ])
            .ExpectsResult(16)
            .WithTheActualSolutionBeing(1687);
}
