using System.Collections.Generic;
using Godot;

namespace Tachyogenesis.Scripts.Interfaces;

public interface ISaveLoadCandidate
{
	string SaveLoadId { get; set; }
	void UpdateSaveDataList(ref Godot.Collections.Dictionary data);
	void SetData(Godot.Collections.Dictionary data);
}
