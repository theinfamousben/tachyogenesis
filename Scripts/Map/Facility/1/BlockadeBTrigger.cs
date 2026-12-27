using System.Collections.Generic;
using Godot;
using Tachyogenesis.Scripts.Interfaces;

namespace Tachyogenesis.Scripts.Map.Facility._1;

public partial class BlockadeBTrigger : Trigger
{
    public override void Entered(Node2D body)
    {
        if (body is not Player) return;

        List<IFreezable> blockade = GetNode<Controller>("/root/Controller").GetNodesInGroup<IFreezable>("BlockadeB");
        foreach (IFreezable node in blockade)
        {
            node.Frozen = false;
        }
    }
}
