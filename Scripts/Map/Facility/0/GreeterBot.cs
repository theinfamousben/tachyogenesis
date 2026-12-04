using System;
using Tachyogenesis.Data.Cutscenes.Facility;
using Tachyogenesis.Scripts.Entity.StaticInteractableObject;

namespace Tachyogenesis.Scripts.Map.Facility._0;

[Obsolete("Not used in game")]
public partial class GreeterBot : CutsceneInitiator
{
	public async override void Interact()
	{
		Controller.InCutscene = true;
		await new Facility0BotSequence().Play(this);
		Controller.InCutscene = false;
	}

	public void AfterInteract()
	{
		
	}
}
