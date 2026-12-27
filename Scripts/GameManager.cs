using System;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Godot;
using Godot.Collections;
using Tachyogenesis.Data;
using Tachyogenesis.Scripts.Interfaces;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts;

public sealed partial class GameManager : Node
{
    [Signal] public delegate void InteractKeyPressedEventHandler();
    private PlayerState _playerState;
    public Dictionary<string, float> Stats { get; private set; } = new();
    public KeyHint.Input InputMethod { get; private set; }
    public string SaveSlot { get; private set; }
    public string SpawnpointId { get; private set; }
    public MusicManager MusicManager { get; private set; }

    public override void _Ready()
    {
        MusicManager = GetNode<MusicManager>("/root/MusicManager");
        Stats.Add("entitiesKilled", 0);
        Stats.Add("enemiesKilled", 0);
    }

    public async Task WaitForAction(string[] actions = null)
    {
        actions ??= ["interact"];
        
        while (actions.Any(k => Input.IsActionJustPressed(k)))
        {
            await WaitOneFrame();
        }
        
        while (!actions.Any(k => Input.IsActionJustPressed(k)))
        {
            await WaitOneFrame();
        }
    }

    public async Task WaitForAction(string action) => await WaitForAction([action]);

    public async Task<string> WaitAndReportAction(string[] actions = null)
    {
        
        actions ??= ["interact"];
        
        while (actions.Any(k => Input.IsActionJustPressed(k)))
        {
            await WaitOneFrame();
        }
        while (true)
        {
            foreach (string action in actions)
            {
                if (Input.IsActionJustPressed(action))
                {
                    return action;
                }
            }

            await WaitOneFrame();
        }
    }
    
    public async Task WaitOneFrame() => await ToSignal(GetTree(), SceneTree.SignalName.ProcessFrame);

    public async Task WaitForSeconds(float seconds)
        => await ToSignal(GetTree().CreateTimer(seconds), SceneTreeTimer.SignalName.Timeout);

    public void SetPlayerState(PlayerState state) => _playerState = state;
    public PlayerState GetPlayerState() => _playerState;

    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("interact")) EmitSignalInteractKeyPressed();

        switch (@event)
        {
            case InputEventMouse:
            case InputEventKey:
                InputMethod = KeyHint.Input.PC;
                break;
            case InputEventJoypadMotion:
            case InputEventJoypadButton:
                InputMethod = Constants.IS_PLAYSTATION
                    ? KeyHint.Input.PS
                    : KeyHint.Input.Xbox;
                break;
            // Setting up PlayStation controllers requires knowing whether the connected controller *is* a PlayStation
            // controller, so it's better to just ask in the beginning which symbols to use / explicitly set it to
            // PlayStation in the PlayStation version via Constants
        }
    }

    public void SaveGame(string spawnpointId, string saveName = "savegame")
    {
        GD.Print("Attempting to save game...");
        var controller = GetNodeOrNull<Controller>("/root/Controller");
        if (controller is null)
        {
            ErrorHelper.Throw(ErrorEnums.SLControllerNodeNotSet);
            return;
        }

        string savePath = $"{Constants.SAVE_DIR}/{saveName}.json";

        Dictionary dataToSave = new()
        {
            { "gameVersion", ProjectSettings.GetSetting("application/config/version") },
            { "saveFileSchema", Constants.SAVE_FILE_SCHEMA },
            { "savedAt", Time.GetDatetimeStringFromSystem() },
            { 
                "game", 
                new Dictionary
                {
                    { "map", controller.CurrentMap },
                    { "spawnpointId", spawnpointId }
                }
            },
            { "stats", Stats }
        };

        foreach (ISaveLoadCandidate node in controller.GetNodesInGroup<ISaveLoadCandidate>("SaveLoadCandidate"))
        {
            node.UpdateSaveDataList(ref dataToSave);
        }

        if (!DirAccess.DirExistsAbsolute(ProjectSettings.GlobalizePath($"{Constants.SAVE_DIR}")))
        {
            ErrorHelper.Warn(ErrorEnums.SLSaveDirectoryNotFound, customMessage: $"Creating at \"{Constants.SAVE_DIR}\"...");
            DirAccess.MakeDirAbsolute(ProjectSettings.GlobalizePath($"{Constants.SAVE_DIR}"));
        }

        using FileAccess saveFile = FileAccess.Open(savePath, FileAccess.ModeFlags.Write);
        if (saveFile is null)
        {
            ErrorHelper.Throw(ErrorEnums.SLSaveFileIsNull, customMessage: $"Save File Path: {savePath}\nAbsolute Path: {ProjectSettings.GlobalizePath(savePath)}\nError: {FileAccess.GetOpenError()}");
            return;
        }

        saveFile.StoreLine(Json.Stringify(dataToSave));
        GD.Print($"Game successfully saved at {ProjectSettings.GlobalizePath(savePath)}");
    }

    public async Task LoadGame(string saveName)
    {
        GD.Print($"Trying to load save at {ProjectSettings.GlobalizePath(Constants.SAVE_DIR)}/{saveName}.json");
        
        if (string.IsNullOrWhiteSpace(saveName))
        {
            ErrorHelper.Throw(ErrorEnums.SLInvalidSaveFileName, Name, $"Save File Name: {saveName}");
            return;
        }

        saveName = saveName.TrimSuffix(".json");
        string savePath = $"{Constants.SAVE_DIR}/{saveName}.json";
        if (!FileAccess.FileExists(savePath))
        {
            ErrorHelper.Throw(ErrorEnums.SLSaveFileNotFound, Name, $"Save file path: {ProjectSettings.GlobalizePath(savePath)}");
            return;
        }

        using FileAccess saveFile = FileAccess.Open(savePath, FileAccess.ModeFlags.Read);
        if (saveFile is null)
        {
            ErrorHelper.Throw(ErrorEnums.SLErrorOpeningSaveFile, Name);
            return;
        }

        var json = new Json();
        Godot.Error error = json.Parse(saveFile.GetAsText());

        if (error != Godot.Error.Ok)
        {
            ErrorHelper.Throw(ErrorEnums.SLErrorParsingSaveFile, Name, $"{error}");
            return;
        }
        
        var save = (Dictionary)json.Data;

        if (!save.TryGetValue("game", out Variant value))
        {
            ErrorHelper.Throw(ErrorEnums.SLNoGameSectionInSaveFile, Name);
            return;
        }

        var game = (Dictionary)value;

        if ((int)save["saveFileSchema"] != Constants.SAVE_FILE_SCHEMA)
        {
            ErrorHelper.Warn(ErrorEnums.SLSaveFileVersionMismatch, Name);
        }

        string[] mapParts = ((string)game["map"]).Split("_");
        string scenePath = $"res://Scenes/Map/{mapParts[0]}/{mapParts[1]}.tscn";
        if (!FileAccess.FileExists(scenePath))
        {
            return; // todo: add error
        }
        
        GetTree().ChangeSceneToFile(scenePath);

        Controller controller;
        int frames = 0;
        
        do
        {
            controller = GetNodeOrNull<Controller>("/root/Controller");
            await WaitOneFrame();
            frames++;
        } while (controller is null);
        
        SpawnpointId = $"{mapParts[0]}_{mapParts[1]}_{game["spawnpointId"]}";
        
        foreach (ISaveLoadCandidate node in controller.GetNodesInGroup<ISaveLoadCandidate>("SaveLoadCandidate"))
        {
            if (save.ContainsKey(node.SaveLoadId))
            {
                node.SetData((Dictionary)save[node.SaveLoadId]);
            }
        }
        
        GD.Print($"Loaded Save (took {frames} frames)");
    }

    public void SetStat(string key, float value) => Stats[key] = value;
    public void IncrementStat(string key)
    {
        if (Stats.ContainsKey(key))
        {
            SetStat(key, Stats[key] + 1);
        }
        else
        {
            SetStat(key, 1);
        }
    }


    // TODO: MOVE THESE SOMEWHERE ELSE; KEEP GAME MANAGER AS SHORT AS POSSIBLE
    public string DirKeysBBCode() => InputMethod switch
    {
        KeyHint.Input.PC => "[img=32x32 region=32,0,32,32]res://Media/Images/UI/keyhint_pc.png[/img]/[img=32x32 region=128,0,32,32]res://Media/Images/UI/keyhint_pc.png[/img]",
        KeyHint.Input.Xbox => "[ICON NOT IMPLEMENTED]",
        KeyHint.Input.PS => "[ICON NOT IMPLEMENTED]",
        // TODO: Implement icons
        _ => throw new ArgumentOutOfRangeException()
    };

    public string InteractKeyBBCode() => InputMethod switch
    {
        KeyHint.Input.PC => "[img=32x32 region=160,0,32,32]res://Media/Images/UI/keyhint_pc.png[/img]",
        KeyHint.Input.Xbox => "[ICON NOT IMPLEMENTED]",
        KeyHint.Input.PS => "[ICON NOT IMPLEMENTED]",
        // TODO: Implement icons
        _ => throw new ArgumentOutOfRangeException()
    };

    public string JumpKeyBBCode() => InputMethod switch
    {
        KeyHint.Input.PC => "[img=32x32 region=224,64,32,32]res://Media/Images/UI/keyhint_pc.png[/img]",
        KeyHint.Input.Xbox => "[img=32x32 region=32,0,32,32]res://Media/Images/UI/keyhint_xbox.png[/img]",
        KeyHint.Input.PS => "[img=32x32 region=32,0,32,32]res://Media/Images/UI/keyhing_ps.png[/img]",
        _ => throw new ArgumentOutOfRangeException()
    };
}
