using System.Threading.Tasks;
using Godot;
using Tachyogenesis.Scripts;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Data.Cutscenes.Facility;

/// <summary>
///     The Cutscene that plays in Level 1 to teach about Humanity
/// </summary>
public class Facility1HumanitySequence : Cutscene
{
    public override async Task Play(Node host)
    {
        if (host is not Controller controller)
        {
            ErrorHelper.Throw(ErrorEnums.CInvalidCutsceneHost, host.Name, $"Type Required: {nameof(Controller)}, given: {nameof(host.GetType)}");
            return;
        }

        EnterCutscene(controller);
        GameManager gameManager = controller.GameManager;
        DialogBox dialog = controller.Dialog;

        dialog.Show();

        await dialog.SystemMessage("When slowing down time, your [img=32x32 region=64,0,32,32]res://Media/Images/UI/hud_icons.png[/img][color=yellow]Humanity[/color] diminishes.");
        await gameManager.WaitForAction();

        await dialog.SystemMessage("If your Humanity drops below 0, you start losing health.");
        await gameManager.WaitForAction();

        controller.Player.CanLoseHumanity = true;
        controller.Player.CanManipulateTime = true;
        foreach (IFreezable node in controller.GetNodesInGroup<IFreezable>("BlockadeA"))
            node.Frozen = false;

        dialog.Hide();
        LeaveCutscene(controller);
    }
}
