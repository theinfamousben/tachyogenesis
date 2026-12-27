using Godot;
using Tachyogenesis.Data;

namespace Tachyogenesis.Scripts.UI;

public partial class TitleScreen : Control
{
    private Button _continueButton; // TEMP: Moved to Warp scene
    private GameManager _gameManager;
    private Button _loadGameButton; 
    private Button _newGameButton;
    private Button _quitButton;
    private Button _settingsButton;

    private LineEdit _l;

    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        _gameManager = GetNode<GameManager>("/root/GameManager");

        _continueButton = GetNode<Button>("ContinueGameButton");
        _newGameButton = GetNode<Button>("NewGameButton");
        _loadGameButton = GetNode<Button>("LoadGameButton");
        _settingsButton = GetNode<Button>("SettingsButton");
        _quitButton = GetNode<Button>("SettingsButton");

        _l = GetNode<LineEdit>("LineEdit");

        _gameManager.MusicManager.RequestPlay("res://Media/Song/Tachyon.mp3");
    }


    // ----- BUTTON CLICKS ---
    private void _OnContinueGame()
    {
        // _continueButton.T/ext = "under construction";

        string[] mapParts = _l.Text.Split("_");
        if (mapParts.Length != 2) return;
        string mapPath = $"res://Scenes/Map/{mapParts[0]}/{mapParts[1]}.tscn";
        if (!FileAccess.FileExists(mapPath)) return;
        GetTree().ChangeSceneToFile(mapPath);
    }

    private void _OnLoadGame()
    {
        if (FileAccess.FileExists($"{Constants.SAVE_DIR}/savegame.json"))
            _ = _gameManager.LoadGame("savegame");

        _loadGameButton.Text = "save first lol";

        // _gameManager.MusicManager.RequestPlay("res://Media/Song/Blue Shift.mp3");
        // GetTree().ChangeSceneToFile("res://Scenes/Dev/Movement.tscn");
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
