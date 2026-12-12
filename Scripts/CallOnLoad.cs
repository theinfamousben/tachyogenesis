using System;
using System.Collections.Generic;
using Tachyogenesis.Data.Cutscenes.Facility;

namespace Tachyogenesis.Scripts;

public class CallOnLoad(Controller host)
{
    
    public readonly Dictionary<string, Action> levels = new()
    {
        { "facility_0", new Levels(host).Facility0 },
        { "facility_1", new Levels(host).Facility1 }
    };
}

internal class Levels
{
    private readonly Controller _host;
    
    internal Levels(Controller host)
    {
        _host = host;
    }
    
    // ----- FACILITY -----

    public void Facility0()
    {
        // _host.Hud.timeScaleContainer.Hide();
        _host.Hud.healthContainer.Hide();

        _ = new Facility0StartSequence().Play(_host);
    }

    public void Facility1()
    {
        // An override for if directly spawning into the level as 
        // to not softlock the player.
        if (_host.GameManager.GetPlayerState() == null)
        {
            _host.Player.inventory.hasTachyoConverter = true;
            _host.Hud.timeScaleContainer.Show();
        }
    }
}