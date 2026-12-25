namespace Tachyogenesis.Types;

public class Item
{
    public short Amount; // uhhh herr enzmann wir können auch shorts benutzen
    public ItemClass ItemClass;
    public string Name;
}

public class Food : Item
{
    public Food(string name, short amount = 0)
    {
        ItemClass = ItemClass.Food;
        Name = name;
        Amount = amount;
    }
}

public enum ItemClass
{
    None,
    Food
}
