using Godot;
using Tachyogenesis.Data.Cutscenes;
using Tachyogenesis.Scripts.UI;

namespace Tachyogenesis.Scripts;

public partial class Intro : Control
{
    public DialogBox Dialog { get; private set; }

    public override void _Ready()
    {
        Dialog = GetNode<DialogBox>("DialogBox");

        PlayIntroSequence();
    }

    private async void PlayIntroSequence()
    {
        await new IntroSequence().Play(this);
    }

    public void FinishCutscene()
    {
        GetTree().ChangeSceneToFile("res://Scenes/Map/facility/0.tscn");
    }
}
