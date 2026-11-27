using System;

public class Inventory
{
    private List<Item> _itemList = new();
    private Dictionary<string, Item> _itemDict = new();

    public Item this[string name]
    {
        get
        {
            if (!_itemDict.TryGetValue(name, out Item item))
                return null;

            return item;
        }
    }
    public Item this[int index]
    {
        get
        {
            if (index < 0 || _itemList.Count <= index)
                return null;

            return _itemList[index];
        }
    }
    public void Add(Item item)
    {
        if (_itemDict.ContainsKey(item.Name)) return;

        _itemList.Add(item);
        _itemDict.Add(item.Name, item);
    }
}