using System;
using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;
using Tachyogenesis.Types;

namespace Tachyogenesis.Data.Cutscenes.Facility;

public class Facility0StartSequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not Controller controller)
        {
            ErrorHelper.ThrowOnceInScene(Errors.InvalidCutsceneHost, customMessage: $"Type Required: {nameof(CutsceneInitiator)}, given: ${nameof(host.GetType)}");
            return;
        }

        EnterCutscene(controller);
        controller.Player.Hide();

        var dialog = controller.Dialog;
        var gameManager = controller.GameManager;

        await gameManager.WaitForSeconds(1f);
        controller.Player.Show();
        dialog.Show();

        await dialog.SystemMessage($"Press {gameManager.DirKeysBBCode()} to move.");
        await gameManager.WaitForKeypress();

        controller.Player.MovementBlocked = false;
        dialog.Hide();

        await gameManager.WaitForKeypress(["move_left", "move_right", "jump"]);
        while (controller.Player.Position.X < 640)
        {
            await gameManager.ToSignal(gameManager.GetTree(), SceneTree.SignalName.ProcessFrame);
        }

        controller.Player.MovementBlocked = true;
        dialog.Show();

        await dialog.SystemMessage($"Press {gameManager.InteractKeyBBCode()} to interact with doors.");
        await gameManager.WaitForKeypress();

        await dialog.SystemMessage($"With this button, you acn open doors and close them.");
        await gameManager.WaitForKeypress();
        
        controller.Player.MovementBlocked = false;
        controller.GetNode<Door>("InteractableObjects/Door1").Locked = false;
        
        dialog.Hide();
        LeaveCutscene(controller);
    }
}
