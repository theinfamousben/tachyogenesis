using Godot;
using Tachyogenesis.Data;

namespace Tachyogenesis.Scripts.UI;

public partial class PauseMenu : Control
{
    private Controller _controller;

    //temp
    private Button _settingsButton;
    private Label _versionLabel;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        _controller = GetNode<Controller>("/root/Controller");
        _settingsButton = GetNode<Button>("SettingsButton");
        _versionLabel = GetNode<Label>("VersionLabel");

        _versionLabel.Text = $"Version {ProjectSettings.GetSetting("application/config/version", "???")}";
    }


    private void OnContinueButton()
    {
        _controller.ResumeGame();
    }

    private void OnQuitButton()
    {
        if (Constants.SKIP_QUIT_CONFIRMATION)
        {
            GetTree().Quit();
        }

        // Unreachable code detected
        Modal.Create(
            this,
            "Confirm Quit",
            "Are you sure you want to quit?",
            (() => GetTree().Quit(), "To Desktop"),
            (() =>
            {
                GetTree().ChangeSceneToFile("res://Scenes/TitleScreen.tscn");
            }, "To Main Menu"),
            (static () => { }, "No"));
    }

    private void OnSettingsButton()
    {
        _settingsButton.Text = "Under Construction";
    }
}
