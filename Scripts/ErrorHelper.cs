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
	
	public static Error GetError(Errors e) => Errors.Find(error => error.errorEnum == e);
	
	private static readonly List<Error> Errors = 
	[
		// --- MISC ---
		new("Camera Clamps Not Set", Scripts.Errors.CameraClampsNotSet),
		new("Outline Material Not Set", Scripts.Errors.OutlineMaterialNotSet),
		new("On-Load Method not declared", Scripts.Errors.OnLoadMethodNotDeclared),
		
		// --- CUTSCENES ---
		new("Invalid Cutscene Host", Scripts.Errors.InvalidCutsceneHost),
	];
	
	// ----- ERRORS -----
	public static void ThrowOnce(Error e, string caller = NotSetPlaceholder, string customMessage = null)
	{
		if (e.thrown) return;
		Throw(e, caller, customMessage);
	}

	public static void ThrowOnce(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null) 
		=> ThrowOnce(GetError(errorEnum), caller, customMessage);

	public static void ThrowOnceInScene(Error e, string caller = NotSetPlaceholder, string customMessage = null)
	{
		if (e.thrownInScene) return;
		Throw(e, caller, customMessage);
	}

	public static void ThrowOnceInScene(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
		=> ThrowOnceInScene(GetError(errorEnum), caller, customMessage);

	public static void Throw(Error e, string caller = NotSetPlaceholder, string customMessage = null)
	{
		GD.PushError($"{caller}: {e.msg}{(customMessage != null ? " -- " : "")}{customMessage}");
		e.thrown = true;
		e.thrownInScene = true;
	}

	public static void Throw(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null) 
		=> Throw(GetError(errorEnum), caller, customMessage);

	// ----- WARNINGS -----

	public static void WarnOnce(Error e, string caller = NotSetPlaceholder, string customMessage = null)
	{
		if (e.thrown) return;
		Warn(e, caller, customMessage);
	}
	
	public static void WarnOnce(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
		=> WarnOnce(GetError(errorEnum), caller, customMessage);
	
	public static void WarnOnceInScene(Error e, string caller = NotSetPlaceholder, string customMessage = null)
	{
		if (e.thrownInScene) return;
		Warn(e, caller, customMessage);
	}

	public static void WarnOnceInScene(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
		=> WarnOnceInScene(GetError(errorEnum), caller, customMessage);
	
	public static void Warn(Error e, string caller = NotSetPlaceholder, string customMessage = null)
	{
		GD.PushWarning($"{caller}: {e.msg}{(customMessage != null ? "\n" : "")}{customMessage}");
		e.thrown = true;
		e.thrownInScene = true;
	}

	public static void Warn(Errors errorEnum, string caller = NotSetPlaceholder, string customMessage = null)
		=> Warn(GetError(errorEnum), caller, customMessage);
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
	OnLoadMethodNotDeclared,
	
	// --- CUTSCENES ---
	InvalidCutsceneHost,
}
