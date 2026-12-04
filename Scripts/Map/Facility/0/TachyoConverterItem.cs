using Godot;
using Tachyogenesis.Data.Cutscenes.Facility;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;

namespace Tachyogenesis.Scripts.Map.Facility._0;

public partial class TachyoConverterItem : CutsceneInitiator
{
	public async override void Interact()
	{
		Controller.InCutscene = true;
		await new Facility0TachyoKinSequence().Play(this);
		Controller.InCutscene = false;
	}
}
