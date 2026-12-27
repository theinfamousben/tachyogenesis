using System;
using Godot;
using Tachyogenesis.Data;
using Tachyogenesis.Types;

namespace Tachyogenesis.Scripts;

public partial class Camera : Camera2D
{
    public Controller Controller;
    public Player Player;
    
    // Called when the node enters the scene tree for the first time.
    public override void _Ready()
    {
        Player = GetNode<Player>("/root/Controller/Player");
        Controller = GetNode<Controller>("/root/Controller");
    }

    // Called every frame. 'delta' is the elapsed time since the previous frame.
    public override void _Process(double delta)
    {
        UpdatePosition();
    }

    public void UpdatePosition()
    {
        CoordinateRange clamps;
        if (Constants.MAX_CAMERA_CLAMPS.TryGetValue(Controller.CurrentMap, out CoordinateRange c))
        {
            clamps = c;
        }
        else
        {
            ErrorHelper.WarnOnceInScene(ErrorEnums.CameraClampsNotSet, Name);
            clamps = new CoordinateRange(float.MinValue, float.MaxValue, float.MinValue, float.MaxValue);
        }
        
        Position = new Vector2(Math.Clamp(Player.Position.X, clamps.X1, clamps.X2), Math.Clamp(Player.Position.Y, clamps.Y1, clamps.Y2));
    }
}