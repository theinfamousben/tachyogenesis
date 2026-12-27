namespace Tachyogenesis.Scripts.Interfaces;

public interface ICollisionOverridable
{
    void EnableCollision();
    void DisableCollision();
    bool CollisionDisableOverride { get; protected set; } 
}