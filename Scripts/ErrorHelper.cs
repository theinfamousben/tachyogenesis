using System.Collections.Generic;
using Godot;

namespace Tachyogenesis.Scripts;

public partial class ErrorHelper : Node
{
    private const string NotSetPlaceholder = "[not set]";

    private static readonly List<Error> Errors =
    [
        // --- MISC ---
        new("Camera Clamps Not Set", ErrorEnums.CameraClampsNotSet),
        new("Outline Material Not Set", ErrorEnums.OutlineMaterialNotSet),
        new("On-Load Method not declared", ErrorEnums.OnLoadMethodNotDeclared),

        // --- CUTSCENES ---
        new("Invalid Cutscene Host", ErrorEnums.CInvalidCutsceneHost),

        // --- SAVE/LOAD ---
        new("Controller Node not set", ErrorEnums.SLControllerNodeNotSet),
        new("Save File created in different version", ErrorEnums.SLSaveFileVersionMismatch),
        new("Could not open save file", ErrorEnums.SLSaveFileIsNull),
        new("Save Directory not found", ErrorEnums.SLSaveDirectoryNotFound),
        new("Node not found in Scene tree", ErrorEnums.SLMissingNodeInTree),
        new("No \"game\" section in save file", ErrorEnums.SLNoGameSectionInSaveFile),
        new("Save File not found", ErrorEnums.SLSaveFileNotFound),
        new("Invalid Save File Name", ErrorEnums.SLInvalidSaveFileName),
        new("Error Opening Save File", ErrorEnums.SLErrorOpeningSaveFile),
        new("Error Parsing File", ErrorEnums.SLErrorParsingSaveFile),
        new("No Song for Level declared", ErrorEnums.NoSongForLevel)
    ];

    public static void SceneChanged()
    {
        foreach (Error e in Errors)
        {
            e.ThrownInScene = false;
        }
    }

    public static Error GetError(ErrorEnums e) => Errors.Find(error => error.ErrorEnum == e);

    // ----- ERRORS -----
    public static void ThrowOnce(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.Thrown) return;
        Throw(e, caller, customMessage);
    }

    public static void ThrowOnce(ErrorEnums errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => ThrowOnce(GetError(errorEnum), caller, customMessage);

    public static void ThrowOnceInScene(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.ThrownInScene) return;
        Throw(e, caller, customMessage);
    }

    public static void ThrowOnceInScene(ErrorEnums errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => ThrowOnceInScene(GetError(errorEnum), caller, customMessage);

    public static void Throw(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        GD.PushError($"{caller}: {e.Msg}{(customMessage != null ? " -- " : "")}{customMessage}");
        e.Thrown = true;
        e.ThrownInScene = true;
    }

    public static void Throw(ErrorEnums errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => Throw(GetError(errorEnum), caller, customMessage);

    // ----- WARNINGS -----

    public static void WarnOnce(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.Thrown) return;
        Warn(e, caller, customMessage);
    }

    public static void WarnOnce(ErrorEnums errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => WarnOnce(GetError(errorEnum), caller, customMessage);

    public static void WarnOnceInScene(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.ThrownInScene) return;
        Warn(e, caller, customMessage);
    }

    public static void WarnOnceInScene(ErrorEnums errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => WarnOnceInScene(GetError(errorEnum), caller, customMessage);

    public static void Warn(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        GD.PushWarning($"{caller}: {e.Msg}{(customMessage != null ? "\n" : "")}{customMessage}");
        e.Thrown = true;
        e.ThrownInScene = true;
    }

    public static void Warn(ErrorEnums errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => Warn(GetError(errorEnum), caller, customMessage);
}

public class Error
{

    public readonly ErrorEnums ErrorEnum;
    public readonly string Msg;
    public bool Thrown;
    public bool ThrownInScene;
    public Error(string msg, ErrorEnums errorEnum, bool thrown = false)
    {
        Msg = msg;
        ErrorEnum = errorEnum;
        Thrown = thrown;
    }

    public void ResetError()
    {
        ThrownInScene = false;
        Thrown = false;
    }
}

public enum ErrorEnums
{
    // --- MISC ---
    CameraClampsNotSet,
    OutlineMaterialNotSet,
    OnLoadMethodNotDeclared,
    NoSongForLevel,

    // --- CUTSCENES ---
    CInvalidCutsceneHost,

    // --- SAVE/LOAD ---
    SLControllerNodeNotSet,
    SLSaveFileVersionMismatch,
    SLSaveFileIsNull,
    SLSaveDirectoryNotFound,
    SLSaveFileNotFound,
    SLMissingNodeInTree,
    SLNoGameSectionInSaveFile,
    SLInvalidSaveFileName,
    SLErrorOpeningSaveFile,
    SLErrorParsingSaveFile,
}
