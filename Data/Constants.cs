using System.Collections.Generic;
using System.Numerics;
using Tachyogenesis.Types;
// ReSharper disable InconsistentNaming

namespace Tachyogenesis.Data;

/// <summary>
/// Global constants for the game go here
/// </summary>
public static class Constants
{
    // ReSharper disable once InconsistentNaming
    public static readonly Dictionary<string, CoordinateRange> MAX_CAMERA_CLAMPS = new()
    {
        // { "facility_0", new CoordinateRange( 0, float.MaxValue,16, 1000 )},
        // { "facility_1", new CoordinateRange( 0, float.MaxValue, 16, float.MaxValue )}
    };

    public const bool IS_PLAYSTATION = false;
    public static readonly Godot.Vector2 DEFAULT_CAMERA_ZOOM = new(2.0f, 2.0f);
    public const string SAVE_DIR = "user://saves";
}