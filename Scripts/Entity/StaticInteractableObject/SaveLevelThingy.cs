using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Scripts.Entity.StaticInteractableObject;

// TODO: rename this goddamn class
public partial class SaveLevelThingy : StaticInteractableObject
{
    public override void Interact()
    {
        base.Interact();

        Modal.Create(
            Controller.CanvasLayer,
            "Save Game",
            "Do you want to save the game?",
            (() => Controller.GameManager.SaveGame("spawn0"), "Yes"),
            (static () => { }, "no"));
    }
}
