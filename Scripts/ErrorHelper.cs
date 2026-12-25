using System.Collections.Generic;
using Godot;

namespace Tachyogenesis.Scripts;

public partial class ErrorHelper : Node
{
    private const string NotSetPlaceholder = "[not set]";

    private static readonly List<Error> Errors =
    [
        // --- MISC ---
        new("Camera Clamps Not Set", Scripts.Errors.CameraClampsNotSet),
        new("Outline Material Not Set", Scripts.Errors.OutlineMaterialNotSet),
        new("On-Load Method not declared", Scripts.Errors.OnLoadMethodNotDeclared),

        // --- CUTSCENES ---
        new("Invalid Cutscene Host", Scripts.Errors.CInvalidCutsceneHost),

        // --- SAVE/LOAD ---
        new("Controller Node not set", Scripts.Errors.SLControllerNodeNotSet),
        new("Save File created in different version", Scripts.Errors.SLSaveFileVersionMismatch),
        new("Could not open save file", Scripts.Errors.SLSaveFileIsNull),
        new("Save Directory not found", Scripts.Errors.SLSaveDirectoryNotFound),
        new("Node not found in Scene tree", Scripts.Errors.SLMissingNodeInTree)
    ];

    public static void SceneChanged()
    {
        foreach (var e in Errors)
        {
            e.ThrownInScene = false;
        }
    }

    public static Error GetError(Errors e) => Errors.Find(error => error.ErrorEnum == e);

    // ----- ERRORS -----
    public static void ThrowOnce(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.Thrown) return;
        Throw(e, caller, customMessage);
    }

    public static void ThrowOnce(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => ThrowOnce(GetError(errorEnum), caller, customMessage);

    public static void ThrowOnceInScene(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.ThrownInScene) return;
        Throw(e, caller, customMessage);
    }

    public static void ThrowOnceInScene(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => ThrowOnceInScene(GetError(errorEnum), caller, customMessage);

    public static void Throw(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        GD.PushError($"{caller}: {e.Msg}{(customMessage != null ? " -- " : "")}{customMessage}");
        e.Thrown = true;
        e.ThrownInScene = true;
    }

    public static void Throw(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => Throw(GetError(errorEnum), caller, customMessage);

    // ----- WARNINGS -----

    public static void WarnOnce(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.Thrown) return;
        Warn(e, caller, customMessage);
    }

    public static void WarnOnce(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => WarnOnce(GetError(errorEnum), caller, customMessage);

    public static void WarnOnceInScene(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        if (e.ThrownInScene) return;
        Warn(e, caller, customMessage);
    }

    public static void WarnOnceInScene(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => WarnOnceInScene(GetError(errorEnum), caller, customMessage);

    public static void Warn(Error e, string caller = NotSetPlaceholder, string customMessage = null)
    {
        GD.PushWarning($"{caller}: {e.Msg}{(customMessage != null ? "\n" : "")}{customMessage}");
        e.Thrown = true;
        e.ThrownInScene = true;
    }

    public static void Warn(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
        => Warn(GetError(errorEnum), caller, customMessage);
}

public class Error
{

    public readonly Errors ErrorEnum;
    public readonly string Msg;
    public bool Thrown;
    public bool ThrownInScene;
    public Error(string msg, Errors errorEnum, bool thrown = false)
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

public enum Errors
{
    // --- MISC ---
    CameraClampsNotSet,
    OutlineMaterialNotSet,
    OnLoadMethodNotDeclared,

    // --- CUTSCENES ---
    CInvalidCutsceneHost,

    // --- SAVE/LOAD ---
    SLControllerNodeNotSet,
    SLSaveFileVersionMismatch,
    SLSaveFileIsNull,
    SLSaveDirectoryNotFound,
    SLMissingNodeInTree
}
