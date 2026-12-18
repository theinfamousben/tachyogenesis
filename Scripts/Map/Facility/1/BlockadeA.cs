using Tachyogenesis.Scripts.PhysicsObject;

namespace Tachyogenesis.Scripts.Map.Facility._1;

public partial class BlockadeA : FallingBlock
{
    public BlockadeA()
    {
        AddToGroup("BlockadeA");
        Frozen = true;
    }
}
