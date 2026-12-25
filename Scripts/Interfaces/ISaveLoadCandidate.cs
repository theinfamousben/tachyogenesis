using Godot.Collections;

namespace Tachyogenesis.Scripts.Interfaces;

public interface ISaveLoadCandidate
{
    string SaveLoadId { get; set; }
    void UpdateSaveDataList(ref Dictionary data);
    void SetData(Dictionary data);
}
