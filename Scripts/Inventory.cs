using System;
using System.Collections.Generic;
using Godot;

namespace Tachyogenesis.Scripts;

public class Inventory
{
    // ----- ITEMS ------
    
    // Unique Items
    public bool HasTachyoConverter = false;


    // ----- METHODS ------
    public Godot.Collections.Dictionary ToDict() => new()
    {
	    { "hasTachyoConverter", HasTachyoConverter },
    };

    public void LoadDict(Godot.Collections.Dictionary dict)
    {
	    foreach ((Variant key, Variant value) in dict)
	    {
		    string k = key.AsString();
		    
		    switch (k)
		    {
			    case "hasTachyoConverter":
				    HasTachyoConverter = (bool) value;
				    break;
		    }
	    }
    }
}