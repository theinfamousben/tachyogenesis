namespace Tachyogenesis.Scripts.Entity.NPC;

public partial class NPC : Entity
{

    protected NPC()
    {

    }
    protected NPCType NPCType { get; init; }
}

public enum NPCType
{
    None,
    Ally,
    Enemy
}
