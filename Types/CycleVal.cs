using System;
using System.Diagnostics.CodeAnalysis;

namespace Tachyogenesis.Types;

public class CycleVal : IEquatable<CycleVal>
{
    public (int min, int max) Range;
    public int Value;

    public bool Equals(CycleVal other) => Value == other.Value;
    public override int GetHashCode() => 0; // hacker boi

    public override bool Equals([NotNullWhen(true)] object obj) => obj is CycleVal other && Equals(other);

    public bool Equals(int other) => Value == other;

    public static CycleVal operator +(CycleVal left, int right)
    {
        left.Value += right;
        if (left.Value > left.Range.max)
            left.Value = left.Range.min;
        return left;
    }

    public static CycleVal operator -(CycleVal left, int right)
    {
        left.Value -= right;
        if (left.Value < left.Range.min)
            left.Value = left.Range.max;
        return left;
    }

    public static CycleVal operator ++(CycleVal v) => v + 1;
    public static CycleVal operator --(CycleVal v) => v - 1;

    public static bool operator ==(CycleVal left, int right) => left!.Equals(right);
    public static bool operator !=(CycleVal left, int right) => !left!.Equals(right);

    public static implicit operator int(CycleVal v) => v.Value;
}
