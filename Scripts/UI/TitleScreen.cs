using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class TitleScreen : Control
{
    private Button _continueButton;
    private GameManager _gameManager;
    private Button _loadGameButton; // TEMP: Moved to Movement Demo
    private Button _newGameButton;
    private Button _quitButton;
    private Button _settingsButton;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        _gameManager = GetNode<GameManager>("/root/GameManager");

        _continueButton = GetNode<Button>("ContinueGameButton");
        _newGameButton = GetNode<Button>("NewGameButton");
        _loadGameButton = GetNode<Button>("LoadGameButton");
        _settingsButton = GetNode<Button>("SettingsButton");
        _quitButton = GetNode<Button>("SettingsButton");

        _gameManager.MusicManager.RequestPlay("res://Media/Song/Tachyon.mp3");
    }


    // ----- BUTTON CLICKS ---
    private void _OnContinueGame()
    {
        _continueButton.Text = "under construction";
    }

    private void _OnLoadGame()
    {
        // _loadGameButton.Text = "under construction";

        GetTree().ChangeSceneToFile("res://Scenes/Dev/Movement.tscn");
    }

    private void _OnSettings()
    {
        _settingsButton.Text = "under construction";
    }

    private void _OnQuit()
    {
        GetTree().Quit();
    }

    private void _OnNewGame()
    {
        _gameManager.MusicManager.Stop();
        GetTree().ChangeSceneToFile("res://Scenes/Intro.tscn");
    }
}
