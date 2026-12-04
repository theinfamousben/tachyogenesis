namespace Tachyogenesis.Types;

public class Item
{
    public string name;
    public ItemClass itemClass;
    public short amount; // uhhh herr enzmann wir können auch shorts benutzen

    public Item()
    {
        
    }
}

public class Food : Item
{
    public Food(string name, short amount = 0)
    {
        itemClass = ItemClass.Food;
        this.name = name;
        this.amount = amount;
    }
}

public enum ItemClass
{
    None,
    Food
}