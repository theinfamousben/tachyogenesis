using Tachyogenesis.Scripts.PhysicsObject;

namespace Tachyogenesis.Scripts.Map.Facility._1;

public partial class BlockadeB : FallingBlock
{
    public BlockadeB()
    {
        AddToGroup("BlockadeB");
        Frozen = true;
    }
}
