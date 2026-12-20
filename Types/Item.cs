namespace Tachyogenesis.Types;

public class Item
{
    public string Name;
    public ItemClass ItemClass;
    public short Amount; // uhhh herr enzmann wir können auch shorts benutzen

    public Item()
    {
        
    }
}

public class Food : Item
{
    public Food(string name, short amount = 0)
    {
        ItemClass = ItemClass.Food;
        this.Name = name;
        this.Amount = amount;
    }
}

public enum ItemClass
{
    None,
    Food
}