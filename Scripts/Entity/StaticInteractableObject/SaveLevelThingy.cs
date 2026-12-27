using Tachyogenesis.Data.Cutscenes.Facility;
using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Scripts.Entity.StaticInteractableObject;

// TODO: rename this goddamn class
public partial class SaveLevelThingy : StaticInteractableObject
{
    private bool _interacted;
    
    public override void Interact()
    {
        base.Interact();

        if (!_interacted)
        {
            Modal.Create(
                Controller.CanvasLayer,
                "Save Game",
                "Do you want to save the game?",
                (() => Controller.GameManager.SaveGame("spawn0"), "Yes"),
                (static () => { }, "no"));
            
        }
        else
        {
            _ = new Facility2TestCutscene().Play(this.Controller);
        }

        _interacted = true;
    }
}
