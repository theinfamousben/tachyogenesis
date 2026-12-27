using System;
using System.Collections.Generic;
using System.Linq;
using Godot;
using Tachyogenesis.Data;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Scripts.UI;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts;

/// <summary>
///     The Head Class for a given Map Level.
/// </summary>
public partial class Controller : Node2D
{
    private double _timeScale;

    // ----- CONSTRUCTOR -----
    public Controller()
    {
        CallOnLoad = new CallOnLoad(this);
    }
    // ----- NODES -----
    public Camera2D Camera { get; private set; }
    public DialogBox Dialog { get; private set; }
    public Hud Hud { get; private set; }
    public Player Player { get; private set; }
    public PauseMenu PauseMenu { get; private set; }
    public GameManager GameManager { get; private set; }
    public MusicManager MusicManager { get; private set; }
    public CanvasLayer CanvasLayer { get; private set; }

    // ----- RANDOM VARS -----
    public double Elapsed { get; private set; }
    public double TimeScale
    {
        get => _timeScale;
        set => _timeScale = Math.Clamp(value, -1D, 1D);
    }

    // i don't wanna cast to float every time ok
    public float FTimeScale
    {
        get => (float)TimeScale;
        set => TimeScale = value;
    }
    public string CurrentMap { get; private set; }
    public bool IsMapLevel => GetSceneFilePath().Contains("Map");
    public CallOnLoad CallOnLoad { get; }

    // ----- GAME BOOLS -----
    public bool InCutscene { get; set; }
    public bool InPauseMenu { get; private set; }

    // ----- METHODS -----
    public override void _Ready()
    {
        TimeScale = 1D;
        Elapsed = 0D;
        CurrentMap = $"{GetSceneFilePath().Split("/")[^2].ToLower()}_{GetSceneFilePath().Split("/")[^1].TrimSuffix(".tscn")}";

        // SET UP NODES
        PauseMenu = GetNode<PauseMenu>("CanvasLayer/PauseMenu");
        Camera = GetNode<Camera2D>("Camera");
        Dialog = GetNode<DialogBox>("CanvasLayer/DialogBox");
        Hud = GetNode<Hud>("CanvasLayer/Hud");
        Player = GetNode<Player>("Player");
        GameManager = GetNode<GameManager>("/root/GameManager");
        CanvasLayer = GetNode<CanvasLayer>("CanvasLayer");
        MusicManager = GameManager.MusicManager;

        PlayerState playerState = GameManager.GetPlayerState();
        if (playerState is not null) LoadPlayerState(playerState);
        if (!string.IsNullOrEmpty(GameManager.SpawnpointId))
        {
            string spawnpointKey = $"{CurrentMap}_{GameManager.SpawnpointId}";
            if (Constants.SPAWNPOINT_LOCATIONS.TryGetValue(spawnpointKey, out Vector2 spawnpoint))
            {
                Player.Position = new Vector2(spawnpoint.X, spawnpoint.Y);
                Player.SpawnPoint = Player.Position;
            }
        }

        try
        {
            MusicManager.RequestPlay(MusicManager.LevelSong[CurrentMap]);
        }
        catch (KeyNotFoundException)
        {
            ErrorHelper.WarnOnceInScene(ErrorEnums.NoSongForLevel);
        } 
        
        
        // Show CanvasLayer, in case it was hidden in the editor
        CanvasLayer.Show();
        Dialog.Hide();
        Camera.Zoom = Constants.DEFAULT_CAMERA_ZOOM;

        ResumeGame(); // call to hide Pause Menu
        Hud.Init(Player.Health);

        try
        {
            CallOnLoad.Levels[CurrentMap].Invoke();
        }
        catch (KeyNotFoundException)
        {
            ErrorHelper.WarnOnceInScene(ErrorEnums.OnLoadMethodNotDeclared, ToString(), $"Map: {CurrentMap}");
        }
    }

    public override void _Process(double delta)
    {
        Elapsed += delta * Math.Sign(TimeScale);
    }

    public void PauseGame()
    {
        InPauseMenu = true;
        PauseMenu.Show();
        Engine.SetTimeScale(0);
    }

    public void ResumeGame()
    {
        InPauseMenu = false;
        PauseMenu.Hide();
        Engine.SetTimeScale(1);
    }

    public void LoadPlayerState(PlayerState state)
    {
        Player.Health = state.Health;
        Player.Humanity = state.Humanity;
        Player.Inventory = state.Inventory;
    }

    // UI actions that are global to the scene should be handled here!!!
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("quit"))
        {
            if (InPauseMenu)
            {
                ResumeGame();
            }
            else
            {
                PauseGame();
            }
        }
    }
    public void SetLevel(string id, bool passPlayerState = true)
    {
        PlayerState state = null;
        if (passPlayerState)
        {
            state = new PlayerState
            {
                Health = Player.Health,
                Humanity = Player.Humanity,
                Inventory = Player.Inventory
            };
        }

        GameManager.SetPlayerState(state);

        string biome = id.Split("_")[0];
        string map = id.Split("_")[1];

        GetTree().ChangeSceneToFile($"res://Scenes/Map/{biome}/{map}.tscn");
    }

    public void FreezeAllPhysicsObjects()
    {
        List<IFreezable> objects =
        [
            .. GetNodesInGroup<IFreezable>("Entity"),
            .. GetNodesInGroup<IFreezable>("PhysicsObject")
        ];

        foreach (IFreezable o in objects)
        {
            o.Frozen = true;
        }
    }

    public void UnfreezeAllPhysicsObjects()
    {
        List<IFreezable> objects =
        [
            .. GetNodesInGroup<IFreezable>("Entity"),
            .. GetNodesInGroup<IFreezable>("PhysicsObject")
        ];

        foreach (IFreezable o in objects)
        {
            o.Frozen = false;
        }
    }

    public List<T> GetNodesInGroup<T>(StringName group) =>
        [.. GetTree().GetNodesInGroup(group).Cast<T>()];
}
