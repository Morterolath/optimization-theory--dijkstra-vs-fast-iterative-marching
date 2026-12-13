internal struct TileCost
{
    internal static readonly TileCost UNWALKABLE = new TileCost { Val = 0 };
    internal static readonly TileCost MIN = new TileCost { Val = 1 };
    internal static readonly TileCost MAX = new TileCost { Val = byte.MaxValue };
    internal byte Val;
    internal bool Equals(TileCost other) => other.Val == Val;
}
