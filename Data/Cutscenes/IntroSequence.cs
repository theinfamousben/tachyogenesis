using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Data.Cutscenes;

/// <summary>
///     The Cutscene that plays upon starting a new game
/// </summary>
public class IntroSequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not Intro intro)
        {
            ErrorHelper.Throw(ErrorEnums.CInvalidCutsceneHost, host.Name, $"Requires {typeof(Intro)} host (has {GetType()})");
            return;
        }

        DialogBox dialog = intro.Dialog;
        var gameManager = intro.GetNode<GameManager>("/root/GameManager");

        await gameManager.WaitForSeconds(1f);
        dialog.Show();
        await gameManager.WaitForSeconds(0.5f);

        await dialog.Typewriter("[i][color=gray]You drowsily open your eyes.[/color][/i]");
        dialog.StartHintTimer();
        await gameManager.WaitForAction();
        dialog.MarkFirstKeypressHandled();

        await dialog.Typewriter("[i]... What is this place?[/i]", "???");
        await gameManager.WaitForAction();

        await dialog.Typewriter(
            "[i][color=gray]The cryogenic hibernation pod from which you emerged let out a tired beep and whirred into standby.[/color][/i]");
        await gameManager.WaitForAction();

        await dialog.Typewriter("...", "???", 1 / 6f);
        await gameManager.WaitForAction();

        await dialog.Typewriter("[i][color=gray]You look around, nervous and confused.[/color][/i]");
        await gameManager.WaitForAction();

        intro.FinishCutscene();
    }
}
