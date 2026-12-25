using Godot;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;

namespace Tachyogenesis.Scripts.Map.Facility._2;

public partial class ToOfficeDoor : Door
{
    public override void Interact()
    {
        base.Interact();

        Controller.Player.Position = new Vector2(-1232f, -16f);
        Controller.Camera.Zoom = new Vector2(3.0f, 3.0f);
    }
}
