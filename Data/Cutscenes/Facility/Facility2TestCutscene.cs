using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Data.Cutscenes.Facility;

public class Facility2TestCutscene : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not Controller controller)
        {
            ErrorHelper.Throw(ErrorEnums.CInvalidCutsceneHost, host.Name);
            return;
        }

        EnterCutscene(controller);
        DialogBox dialog = controller.Dialog;
        GameManager gameManger = controller.GameManager;

        int response;

        dialog.Show();
        response = await dialog.Say(["one option"]);
        await dialog.Typewriter($"You chose response {response}!");
        await gameManger.WaitForAction();
        response = await dialog.Say(["one option", "two options"]);
        await dialog.Typewriter($"You chose response {response}!");
        await gameManger.WaitForAction();
        response = await dialog.Say(["one option", "two options", "three options"]);
        await dialog.Typewriter($"You chose response {response}!");
        await gameManger.WaitForAction();
        response = await dialog.Say(["one option", "two options", "three options", "four options"]);
        await dialog.Typewriter($"You chose response {response}!");
        await gameManger.WaitForAction();

        dialog.Hide();

        LeaveCutscene(controller);
    }
}
