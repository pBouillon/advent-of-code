namespace _2015.Day01;

public class SolverTest : TestEngine<Solver201501, string, int>
{
    public override Puzzle PartOne => new()
    {
        Example = new Example
        {
            Input = ")())())",
            Result = -3,
        },
        Solution = 138,
    };

    public override Puzzle PartTwo => new()
    {
        Example = new Example
        {
            Input = "()())",
            Result = 5,
        },
        Solution = 1771,
    };
}
