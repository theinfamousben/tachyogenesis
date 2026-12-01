using System;
using System.Collections.Generic;
using System.Linq;
using Godot;

namespace Tachyogenesis.Scripts;

public partial class ErrorHelper : Node
{
    private const string NotSetPlaceholder = "[not set]";

    public static void SceneChanged()
    {
        foreach (var e in Errors)
        {
            e.thrownInScene = false;
        }
    }
    
    private static readonly List<Error> Errors = 
    [
        // --- MISC ---
        new("Camera Clamps Not Set", Scripts.Errors.CameraClampsNotSet),
        new("Outline Material Not Set", Scripts.Errors.OutlineMaterialNotSet),
        
        // --- CUTSCENES ---
        new("Invalid Cutscene Host", Scripts.Errors.InvalidCutsceneHost),
    ];
    
    public static void ThrowOnce(Error e, string caller = NotSetPlaceholder)
    {
        if (e.thrown) return;
        Throw(e, caller);
    }

    public static void ThrowOnce(Errors errorEnum, string caller = NotSetPlaceholder) => ThrowOnce(GetError(errorEnum), caller);

    public static void ThrowOnceInScene(Error e, string caller = NotSetPlaceholder)
    {
        if (e.thrownInScene) return;
        Throw(e, caller);
    }

    public static void ThrowOnceInScene(Errors errorEnum, string caller = NotSetPlaceholder)
        => ThrowOnceInScene(GetError(errorEnum), caller);

    public static void Throw(Error e, string caller = NotSetPlaceholder)
    {
        GD.PrintErr($"{caller}: {e.msg}");
        e.thrown = true;
        e.thrownInScene = true;
    }

    public static void Throw(Errors errorEnum, string caller = NotSetPlaceholder) => Throw(GetError(errorEnum), caller);

    public static Error GetError(Errors e) => Errors.Find(error => error.errorEnum == e);
}

public class Error
{
    public Error(string msg, Errors errorEnum, bool thrown = false)
    {
        this.msg = msg;
        this.errorEnum = errorEnum;
        this.thrown = thrown;
    }

    public void ResetError()
    {
        thrownInScene = false;
        thrown = false;
    }

    public readonly Errors errorEnum;
    public readonly string msg;
    public bool thrownInScene;
    public bool thrown = false;
}
public enum Errors
{
    // --- MISC ---
    CameraClampsNotSet,
    OutlineMaterialNotSet,
    
    // --- CUTSCENES ---
    InvalidCutsceneHost,
}