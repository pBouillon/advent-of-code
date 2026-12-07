namespace AdventOfCode.Utils.Matrix;

/// <summary>
/// A displacement on the grid. A vector is relative: it has no position,
/// only a delta from one coordinate to another.
/// </summary>
/// <param name="Dx">The horizontal displacement</param>
/// <param name="Dy">The vertical displacement</param>
public readonly record struct Vector(long Dx, long Dy)
{
    public static Vector Between(Coordinate from, Coordinate to) =>
        new(to.X - from.X, to.Y - from.Y);

    public Vector Reversed() => new(-Dx, -Dy);

    public long ManhattanLength => Math.Abs(Dx) + Math.Abs(Dy);

    public Coordinate AppliedTo(Coordinate coordinate) =>
        coordinate with
        {
            X = coordinate.X + Dx,
            Y = coordinate.Y + Dy,
        };
}
