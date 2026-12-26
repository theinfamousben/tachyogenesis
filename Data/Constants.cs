using System.Collections.Generic;
using Godot;
using Tachyogenesis.Types;
// ReSharper disable InconsistentNaming

namespace Tachyogenesis.Data;

/// <summary>
///     Global constants for the game go here
/// </summary>
public static class Constants
{

    public const bool IS_PLAYSTATION = false;

    public const bool SKIP_QUIT_CONFIRMATION = true;
    public static readonly Dictionary<string, CoordinateRange> MAX_CAMERA_CLAMPS = new()
    {
        // { "facility_0", new CoordinateRange(0, float.MaxValue,16, 1000) },
        // { "facility_1", new CoordinateRange(0, float.MaxValue, 16, float.MaxValue) }
    };

    public static readonly Dictionary<string, Vector2> SPAWNPOINT_LOCATIONS = new()
    {
        {
            "facility_2_spawn0", new Vector2(-144f, -16f)
        }
    };
    public static readonly Vector2 DEFAULT_CAMERA_ZOOM = new(2.0f, 2.0f);
    public static readonly string SAVE_DIR = OS.HasFeature("editor") ? "res://custom_user/saves" : "user://saves";
}
