using System;
using System.Collections.Generic;
using System.Linq;
using Tachyogenesis.Data.Cutscenes.Facility;

namespace Tachyogenesis.Scripts;

public class CallOnLoad(Controller host)
{
    public readonly Dictionary<string, Action> levels = new()
    {
        { "facility_0", new Levels(host).Facility0 },
        { "facility_1", new Levels(host).Facility1 },
    };
}

internal class Levels
{
    // ReSharper disable once InconsistentNaming
    // i'm not typing _ a million times
    private readonly Controller host;
    
    internal Levels(Controller host)
    {
        this.host = host;
    }
    
    // ----- FACILITY -----

    internal void Facility0()
    {
        // _host.Hud.timeScaleContainer.Hide();
        host.Hud.healthContainer.Hide();
        host.Player.CanLoseHumanity = false;

        _ = new Facility0StartSequence().Play(host);
    }

    internal void Facility1()
    {
        // An override for if directly spawning into the level as 
        // to not softlock the player.
        if (host.GameManager.GetPlayerState() == null)
        {
            host.Player.inventory.hasTachyoConverter = true;
            host.Hud.timeScaleContainer.Show();
        }

        host.Player.CanLoseHumanity = false;
        foreach (var node in host.GetNodesInGroup<IFreezable>("BlockadeA"))
            node.Frozen = true;
        foreach (var node in host.GetNodesInGroup<IFreezable>("BlockadeB"))
            node.Frozen = true;
        
        _ = new Facility1HumanitySequence().Play(host);
    }
}