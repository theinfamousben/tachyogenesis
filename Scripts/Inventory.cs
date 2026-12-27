using Godot;
using Godot.Collections;

namespace Tachyogenesis.Scripts;

public class Inventory
{
    // ----- ITEMS ------

    // Unique Items
    public bool HasTachyoConverter;


    // ----- METHODS ------
    public Dictionary ToDict() => new()
    {
        {
            "hasTachyoConverter", HasTachyoConverter
        }
    };

    public void LoadDict(Dictionary dict)
    {
        foreach ((Variant key, Variant value) in dict)
        {
            string k = key.AsString();

            switch (k)
            {
                case"hasTachyoConverter":
                    HasTachyoConverter = (bool)value;
                    break;
            }
        }
    }
}
