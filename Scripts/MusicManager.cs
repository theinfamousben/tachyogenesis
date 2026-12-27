using System.Collections.Generic;
using Godot;

namespace Tachyogenesis.Scripts;

public partial class MusicManager : AudioStreamPlayer
{
    public static Dictionary<string, string> LevelSong = new()
    {
        { "facility_0", "res://Media/Song/Unknown Place.mp3" },
        { "facility_1", "res://Media/Song/Unknown Place.mp3" },
        { "facility_2", "res://Media/Song/Unknown Place.mp3" },
    };
    
    public string CurrentSongPath { get; private set; }
    
    public override void _Ready()
    {
        Bus = "Music";
    }

    public void RequestPlay(string path)
    {
        if (path == CurrentSongPath) return;
        
        CurrentSongPath = path;
        
        Stream = GD.Load<AudioStream>(path);
        Play();
    }
}
