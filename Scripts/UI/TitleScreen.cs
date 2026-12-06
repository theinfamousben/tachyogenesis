using Godot;

namespace Tachyogenesis.Scripts.UI;

public partial class TitleScreen : Control
{
	private Button _continueButton;
	private Button _newGameButton;
	private Button _loadGameButton;
	private Button _settingsButton;
	private Button _quitButton;
	
	// Called when the node enters the scene tree for the first time.
	public override void _Ready()
	{
		_continueButton = GetNode<Button>("ContinueGameButton");
		_newGameButton = GetNode<Button>("NewGameButton");
		_loadGameButton = GetNode<Button>("LoadGameButton");
		_settingsButton = GetNode<Button>("SettingsButton");
		_quitButton = GetNode<Button>("SettingsButton");
	}

	private void _OnContinueGame()
	{
		_continueButton.Text = "under construction";
	}

	private void _OnLoadGame()
	{
		_loadGameButton.Text = "under construction";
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
		GetTree().ChangeSceneToFile("res://Scenes/Intro.tscn");
	}
}
