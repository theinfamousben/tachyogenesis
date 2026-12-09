using System;
using System.Collections.Generic;
using Tachyogenesis.Data.Cutscenes.Facility;

namespace Tachyogenesis.Scripts;

public class CallOnLoad(Controller host)
{
    public readonly Dictionary<string, Action> levels = new()
    {
        { "facility_0", new Levels(host).Facility0 },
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
}