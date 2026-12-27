using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;
using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Data.Cutscenes.Facility;

/// <summary>
///     The cutscene that plays upon picking up the Tachyokinetic Converter
/// </summary>
public class Facility0TachyoKinSequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not CutsceneInitiator cutscene)
        {
            ErrorHelper.Throw(
                ErrorEnums.CInvalidCutsceneHost,
                host.Name,
                "Type Required: Scripts.Entity.StaticInteractableObject.CutsceneInitiator");
            return;
        }

        DialogBox dialog = cutscene.Controller.Dialog;
        var gameManager = cutscene.GetNode<GameManager>("/root/GameManager");
        cutscene.Controller.Player.MovementBlocked = true;

        cutscene.Controller.Hud.Hide();
        dialog.Show();

        await dialog.SystemMessage("You pick up a weird-looking device.");
        await gameManager.WaitForAction();

        await dialog.Typewriter("Hmm.. What's this?", "???");
        await gameManager.WaitForAction();

        await dialog.SystemMessage(
            "This is a Tachyokinetic converter. It can be used to manipulate relative time scale, while preserving the user's temporal inertia.");
        await gameManager.WaitForAction();

        await dialog.SystemMessage("Hold down L / Right Stick down to slow down time.");
        await gameManager.WaitForAction();

        await dialog.SystemMessage("Hold P / Right Stick up to accelerate time.");
        await gameManager.WaitForAction();

        dialog.Hide();
        cutscene.Controller.Player.Inventory.HasTachyoConverter = true;
        cutscene.Controller.Hud.Show();
        cutscene.Controller.Hud.TimeScaleContainer.Show();
        cutscene.Controller.Hud.HumanityContainer.Show();
        cutscene.Controller.Hud.HealthContainer.Show();

        cutscene.GetNode<Door>("../Door4").Locked = false;
        cutscene.GetNode<Door>("../ToF1Door").Locked = false;
        LeaveCutscene(cutscene.GetNode<Controller>("/root/Controller"));
        cutscene.QueueFree();
    }
}
