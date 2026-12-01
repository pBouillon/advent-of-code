using System.Text.RegularExpressions;
using Shouldly;
using Xunit;

namespace _2025.Day10;

public class Solver202510() : Solver<Machine[], int>(year: 2025, day: 10)
{
    public override int PartOne(Machine[] machines) => machines.Aggregate(seed: 0, (sum, machine) =>
        {
            var graph = IndicatorLightDiagramCircuitGraph.BuildFor(machine);

            var allLightTurnedOffState = machine.IndicatorLightDiagram.Lights.Replace(
                IndicatorLightDiagram.LightSwitchedOnIndicator,
                IndicatorLightDiagram.LightSwitchedOffIndicator
            );

            var shortestPathLength = graph.ShortestPathLength(
                from: new IndicatorLightDiagram(allLightTurnedOffState),
                to: machine.IndicatorLightDiagram
            );

            return sum + shortestPathLength;
        });

    public override int PartTwo(Machine[] machines) => machines.Aggregate(seed: 0, (sum, machine) =>
        {
            var graph = JoltageRequirementsCircuitGraph.BuildFor(machine);

            var initialJoltage = new int[machine.IndicatorLightDiagram.Lights.Length];

            var shortestPathLength = graph.ShortestPathLength(
                from: new JoltageRequirements(initialJoltage),
                to: machine.JoltageRequirements
            );

            return sum + shortestPathLength;
        });

    public override Machine[] ParseInput(IEnumerable<string> input) =>
        [
            .. input.Select(line =>
            {
                var lights = Regex.Match(line, @"\[([^\]]*)\]").Groups[1].Value;

                var indicatorLightDiagram = new IndicatorLightDiagram(lights);

                var buttons = Regex
                    .Matches(line, @"\(([^)]*)\)")
                    .Select(m => m.Groups[1].Value.Split(',').Select(int.Parse).ToArray())
                    .Select(indexes => new Button(indexes))
                    .ToArray();

                var joltageRequirements = Regex
                    .Match(line, @"\{([^\]]*)\}")
                    .Groups[1]
                    .Value.Split(',')
                    .Select(requirement => int.Parse(requirement))
                    .ToArray();

                return new Machine(
                    indicatorLightDiagram,
                    buttons,
                    new JoltageRequirements(joltageRequirements)
                );
            }),
        ];
}

public sealed record IndicatorLightDiagram(string Lights)
{
    public const char LightSwitchedOffIndicator = '.';
    public const char LightSwitchedOnIndicator = '#';

    public IndicatorLightDiagram AfterPressing(Button button) =>
        new(
            string.Concat(
                Lights.Select(
                    (light, index) =>
                        button.WiredLightIndexes.Contains(index)
                            ? (
                                light == LightSwitchedOnIndicator
                                    ? LightSwitchedOffIndicator
                                    : LightSwitchedOnIndicator
                            )
                            : light
                )
            )
        );

    public override string ToString() => Lights;
}

public sealed record Button(params int[] WiredLightIndexes)
{
    private readonly string _wiredLightIndexes = string.Join(',', WiredLightIndexes);

    public bool Equals(Button? other) =>
        other is not null && _wiredLightIndexes == other._wiredLightIndexes;

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(_wiredLightIndexes);

    public override string ToString() => $"({_wiredLightIndexes})";
}

public sealed record JoltageRequirements(int[] Joltage)
{
    private readonly string _joltage = string.Join(',', Joltage);

    public JoltageRequirements AfterPressing(Button button) =>
        new([
            .. Joltage.Select(
                (joltage, index) => button.WiredLightIndexes.Contains(index) ? joltage + 1 : joltage
            ),
        ]);

    public bool IsWithin(JoltageRequirements target) =>
        Joltage.Zip(target.Joltage).All(joltage => joltage.First <= joltage.Second);

    public bool Equals(JoltageRequirements? other) =>
        other is not null && Joltage.SequenceEqual(other.Joltage);

    public override int GetHashCode() => StringComparer.Ordinal.GetHashCode(_joltage);

    public override string ToString() => $"({string.Join(',', Joltage)})";
}

public sealed record Machine(
    IndicatorLightDiagram IndicatorLightDiagram,
    Button[] Buttons,
    JoltageRequirements JoltageRequirements
);

public sealed class IndicatorLightDiagramCircuitGraph
{
    private readonly Dictionary<
        IndicatorLightDiagram,
        Dictionary<Button, IndicatorLightDiagram>
    > _graph = [];

    public static IndicatorLightDiagramCircuitGraph BuildFor(Machine machine)
    {
        var circuitGraph = new IndicatorLightDiagramCircuitGraph();

        var pendingStates = new Queue<IndicatorLightDiagram>([machine.IndicatorLightDiagram]);
        var exploredStates = new HashSet<IndicatorLightDiagram>();

        while (pendingStates.Count != 0)
        {
            var current = pendingStates.Dequeue();

            if (exploredStates.Contains(current))
                continue;

            circuitGraph._graph[current] = machine.Buttons.ToDictionary(
                button => button,
                current.AfterPressing
            );

            var transitions = circuitGraph._graph[current];
            foreach (var state in transitions.Values)
            {
                if (!circuitGraph._graph.ContainsKey(state))
                {
                    pendingStates.Enqueue(state);
                }
            }

            exploredStates.Add(current);
        }

        return circuitGraph;
    }

    public int ShortestPathLength(IndicatorLightDiagram from, IndicatorLightDiagram to)
    {
        if (from == to)
        {
            return 0;
        }

        var pendingStates = new Queue<IndicatorLightDiagram>([from]);
        var distances = new Dictionary<IndicatorLightDiagram, int> { [from] = 0 };

        while (pendingStates.Count != 0)
        {
            var current = pendingStates.Dequeue();
            var distance = distances[current];

            foreach (var (_, nextState) in _graph[current])
            {
                if (distances.ContainsKey(nextState))
                    continue;

                if (nextState == to)
                    return distance + 1;

                distances[nextState] = distance + 1;
                pendingStates.Enqueue(nextState);
            }
        }

        throw new InvalidOperationException(
            $"No sequence of button presses leads from {from} to {to}."
        );
    }
}

public sealed class JoltageRequirementsCircuitGraph
{
    private readonly Dictionary<
        JoltageRequirements,
        Dictionary<Button, JoltageRequirements>
    > _graph = [];

    public static JoltageRequirementsCircuitGraph BuildFor(Machine machine)
    {
        var circuitGraph = new JoltageRequirementsCircuitGraph();

        var initialJoltage = new int[machine.IndicatorLightDiagram.Lights.Length];
        var pendingStates = new Queue<JoltageRequirements>([new(initialJoltage)]);
        var exploredStates = new HashSet<JoltageRequirements>();

        while (pendingStates.Count != 0)
        {
            var current = pendingStates.Dequeue();

            if (exploredStates.Contains(current))
                continue;

            circuitGraph._graph[current] = machine
                .Buttons.Select(button => (Button: button, State: current.AfterPressing(button)))
                .Where(transition => transition.State.IsWithin(machine.JoltageRequirements))
                .ToDictionary(transition => transition.Button, transition => transition.State);

            var transitions = circuitGraph._graph[current];
            foreach (var state in transitions.Values)
            {
                if (!circuitGraph._graph.ContainsKey(state))
                {
                    pendingStates.Enqueue(state);
                }
            }

            exploredStates.Add(current);
        }

        return circuitGraph;
    }

    public int ShortestPathLength(JoltageRequirements from, JoltageRequirements to)
    {
        if (from == to)
        {
            return 0;
        }

        var pendingStates = new Queue<JoltageRequirements>([from]);
        var distances = new Dictionary<JoltageRequirements, int> { [from] = 0 };

        while (pendingStates.Count != 0)
        {
            var current = pendingStates.Dequeue();
            var distance = distances[current];

            foreach (var (_, nextState) in _graph[current])
            {
                if (distances.ContainsKey(nextState))
                    continue;

                if (nextState == to)
                    return distance + 1;

                distances[nextState] = distance + 1;
                pendingStates.Enqueue(nextState);
            }
        }

        throw new InvalidOperationException(
            $"No sequence of button presses leads from {from} to {to}."
        );
    }
}

public class SolverTest : TestEngine<Solver202510, Machine[], int>
{
    private readonly Machine[] _exampleMachines =
    [
        new Machine(
            new IndicatorLightDiagram(".##."),
            [
                new Button(3),
                new Button(1, 3),
                new Button(2),
                new Button(2, 3),
                new Button(0, 2),
                new Button(0, 1),
            ],
            new JoltageRequirements([3, 4, 5, 7])
        ),
        new Machine(
            new IndicatorLightDiagram("...#."),
            [
                new Button(0, 2, 3, 4),
                new Button(2, 3),
                new Button(0, 4),
                new Button(0, 1, 2),
                new Button(1, 2, 3, 4),
            ],
            new JoltageRequirements([7, 5, 12, 7, 2])
        ),
        new Machine(
            new IndicatorLightDiagram(".###.#"),
            [
                new Button(0, 1, 2, 3, 4),
                new Button(0, 3, 4),
                new Button(0, 1, 2, 4, 5),
                new Button(1, 2),
            ],
            new JoltageRequirements([10, 11, 11, 5, 10, 5])
        ),
    ];

    public override Puzzle PartOne =>
        PuzzleBuilder
            .FromInput([
                "[.##.] (3) (1,3) (2) (2,3) (0,2) (0,1) {3,5,4,7}",
                "[...#.] (0,2,3,4) (2,3) (0,4) (0,1,2) (1,2,3,4) {7,5,12,7,2}",
                "[.###.#] (0,1,2,3,4) (0,3,4) (0,1,2,4,5) (1,2) {10,11,11,5,10,5}",
            ])
            .ParsedAs(_exampleMachines)
            .ExpectsResult(
                2 // One way to do this is by pressing the last two buttons ((0,2) and (0,1)) once each
                    + 3 // One way to achieve this is by pressing the last three buttons ((0,4), (0,1,2), and (1,2,3,4)) once each
                    + 2 // One way to do this is by pressing buttons (0,3,4) and (0,1,2,4,5) once each
            )
            .WithTheActualSolutionBeing(545);

    public override Puzzle PartTwo =>
        PuzzleBuilder
            .FromParsedInput(_exampleMachines)
            .ExpectsResult(
                10 // One way to do this is by pressing (3) once, (1,3) three times, (2,3) three times, (0,2) once, and (0,1) twice.
                    + 12 // One way to do this is by pressing (0,2,3,4) twice, (2,3) five times, and (0,1,2) five times.
                    + 11 // One way to do this is by pressing (0,1,2,3,4) five times, (0,1,2,4,5) five times, and (1,2) once.
            )
            .WithTheActualSolutionBeing(default, skipTests: true);

    [Fact]
    public void PressingAButtonShouldToggleAsExpected()
    {
        var lightsPanel = new IndicatorLightDiagram(".#.");

        lightsPanel.AfterPressing(new Button(1, 2)).Lights.ShouldBe("..#");
    }
}
