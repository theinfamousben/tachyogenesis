using Tachyogenesis.Scripts.PhysicsObject;

namespace Tachyogenesis.Scripts.Map.Facility._1;

public partial class Parkour : FallingBlock
{
    public Parkour()
    {
        AddToGroup("Parkour");
        Frozen = true;
    }
}
