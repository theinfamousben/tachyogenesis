using System;
using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;
using Tachyogenesis.Types;

namespace Tachyogenesis.Data.Cutscenes.Facility;

/// <summary>
/// The Cutscene that plays after the Intro is done to teach basic movement and interacting
/// </summary>
public class Facility0StartSequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not Controller controller)
        {
            ErrorHelper.Throw(Errors.CInvalidCutsceneHost, this.ToString(), $"Type Required: {nameof(CutsceneInitiator)}, given: {nameof(host.GetType)}");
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
        await gameManager.WaitForAction();

        controller.Player.MovementBlocked = false;
        dialog.Hide();

        await gameManager.WaitForAction(["move_left", "move_right", "jump"]);
        await gameManager.WaitForSeconds(3f);

        controller.Player.MovementBlocked = true;
        dialog.Show();

        await dialog.SystemMessage($"Press {gameManager.JumpKeyBBCode()} to Jump.");
        await gameManager.WaitForAction();

        controller.Player.MovementBlocked = false;
        dialog.Hide();

        await controller.ToSignal(controller.GetNode<Trigger>("Triggers/CutsceneContinueTrigger1"), Area2D.SignalName.BodyEntered);

        controller.Player.MovementBlocked = true;
        dialog.Show();

        await dialog.SystemMessage($"Press {gameManager.InteractKeyBBCode()} to interact with objects like Doors.");
        await gameManager.WaitForAction();

        await dialog.SystemMessage($"With this button, you can open doors and close them.");
        await gameManager.WaitForAction();

        // HACK: I need the player to be able to interact with a door while this cutscene is active, so I'm
        //       changing the controller flag inside the cutscene. Pretty funny to change the flag saying
        //       "IN CUTSCENE" to false, through the cutscene itself...
        controller.InCutscene = false; 
        
        controller.Player.MovementBlocked = false;
        controller.GetNode<Door>("InteractableObjects/Door1").Locked = false;
        
        dialog.Hide();
        
        await controller.ToSignal(controller.GetNode<Trigger>("Triggers/CutsceneContinueTrigger2"), Area2D.SignalName.BodyEntered);

        controller.InCutscene = true;
        
        controller.Player.MovementBlocked = true;
        dialog.Show();

        await dialog.SystemMessage($"You can also wall-jump by pressing {gameManager.JumpKeyBBCode()} while touching a wall.");
        await gameManager.WaitForAction();

        await dialog.SystemMessage($"You can only do this once, though...");
        await gameManager.WaitForAction();
        
        dialog.Hide();
        
        LeaveCutscene(controller);
    }
}
