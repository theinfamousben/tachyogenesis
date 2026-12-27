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
        GD.Print(response);
        await gameManger.WaitForSeconds(1);
        response = await dialog.Say(["one option", "two options"]);
        GD.Print(response);
        await gameManger.WaitForSeconds(1);
        response = await dialog.Say(["one option", "two options", "three options"]);
        GD.Print(response);
        await gameManger.WaitForSeconds(1);
        response = await dialog.Say(["one option", "two options", "three options", "four options"]);
        GD.Print(response);
        await gameManger.WaitForSeconds(1);

        dialog.Hide();

        LeaveCutscene(controller);
    }
}
