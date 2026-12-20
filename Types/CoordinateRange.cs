namespace Tachyogenesis.Types;

public class CoordinateRange(float x1, float x2, float y1, float y2)
{
    public CoordinateRange() : this(float.MinValue, float.MaxValue, float.MinValue, float.MaxValue) { }
    
    public readonly float X1 = x1;
    public readonly float X2 = x2;
    public readonly float Y1 = y1;
    public readonly float Y2 = y2;
}