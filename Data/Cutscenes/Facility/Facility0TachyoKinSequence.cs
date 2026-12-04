using System;
using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;

namespace Tachyogenesis.Data.Cutscenes.Facility;

public class Facility0TachyoKinSequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not CutsceneInitiator cutscene)
        {
            ErrorHelper.Throw(
                Errors.InvalidCutsceneHost, 
                customMessage: "Type Required: Scripts.Entity.StaticInteractableObject.CutsceneInitiator");
            return;
        }

        var dialog = cutscene.Controller.Dialog;
        
        cutscene.Controller.Hud.Hide();
        dialog.Show();

        await dialog.SystemMessage("You pick up a weird-looking device.");
        await dialog.WaitForKeypress();

        await dialog.Typewriter("Hmm.. What's this?", "???");
        await dialog.WaitForKeypress();

        await dialog.SystemMessage(
            "This is a Tachyokinetic converter. It can be used to manipulate relative time scale, while preserving the user's temporal inertia.");
        await dialog.WaitForKeypress();
        
        await dialog.SystemMessage("Hold down L / Right Stick down to slow down time.");
        await dialog.WaitForKeypress();

        await dialog.SystemMessage("Hold P / Right Stick up to accelerate time.");
        await dialog.WaitForKeypress();

        cutscene.GetNode<Door>("../Door1").Open();
        
        dialog.Hide();
        cutscene.Controller.Hud.Show();

        cutscene.QueueFree();
    }
}