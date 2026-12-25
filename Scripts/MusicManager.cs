using Godot;

namespace Tachyogenesis.Scripts;

public partial class MusicManager : AudioStreamPlayer
{
    public override void _Ready()
    {
        Bus = "Music";
    }

    public void RequestPlay(string path)
    {
        Stream = GD.Load<AudioStream>(path);
        Play();
    }
}
