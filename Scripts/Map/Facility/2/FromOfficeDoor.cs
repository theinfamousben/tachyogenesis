using Godot;
using Tachyogenesis.Data;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;

namespace Tachyogenesis.Scripts.Map.Facility._2;

public partial class FromOfficeDoor : Door
{
    public override void Interact()
    {
        base.Interact();

        Controller.Player.Position = new Vector2(272f, -16f);
        Controller.Camera.Zoom = Constants.DEFAULT_CAMERA_ZOOM;
    }
}
