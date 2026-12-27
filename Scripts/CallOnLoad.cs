using System;
using System.Collections.Generic;
using Tachyogenesis.Data.Cutscenes.Facility;
using Tachyogenesis.Scripts.Interfaces;

namespace Tachyogenesis.Scripts;

public class CallOnLoad(Controller host)
{
    public readonly Dictionary<string, Action> Levels = new()
    {
        {
            "facility_0", new Levels(host).Facility0
        },
        {
            "facility_1", new Levels(host).Facility1
        },
        {
            "facility_2", new Levels(host).Facility2
        }
    };
}

file class Levels
{
    // ReSharper disable once InconsistentNaming
    // i'm not typing _ a million times
    private readonly Controller host;

    internal Levels(Controller host)
    {
        this.host = host;
    }

    // ----- FACILITY -----

    // An override for if directly spawning into the level as 
    // to not softlock the player.
    private void FacilityHandleDirectStart()
    {
        if (host.GameManager.GetPlayerState() is not null) return;
        host.Player.Inventory.HasTachyoConverter = true;
        host.Hud.TimeScaleContainer.Show();
        host.Hud.HumanityContainer.Show();
    }


    internal void Facility0()
    {
        // _host.Hud.timeScaleContainer.Hide();
        host.Hud.HealthContainer.Hide();
        host.Player.CanLoseHumanity = false;

        _ = new Facility0StartSequence().Play(host);
    }

    internal void Facility1()
    {
        FacilityHandleDirectStart();

        host.Player.CanLoseHumanity = false;
        host.Player.CanManipulateTime = false;
        foreach (IFreezable node in host.GetNodesInGroup<IFreezable>("BlockadeA"))
            node.Frozen = true;
        foreach (IFreezable node in host.GetNodesInGroup<IFreezable>("BlockadeB"))
            node.Frozen = true;

        _ = new Facility1HumanitySequence().Play(host);
    }

    internal void Facility2()
    {
        FacilityHandleDirectStart();

        // _ = new Facility2TestCutscene().Play(host);
    }
}
