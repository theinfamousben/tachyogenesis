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
            ErrorHelper.Throw(Errors.InvalidCutsceneHost);
            return;
        }

        var dialog = cutscene.controller.Dialog;
        
        cutscene.controller.Hud.Hide();
        dialog.Show();

        await dialog.Typewriter("[color=gray][i]You pick up a weird-looking device.[/i][/color]");
        await dialog.WaitForKeypress();
        
        dialog.Hide();
        cutscene.controller.Hud.Show();
    }
}