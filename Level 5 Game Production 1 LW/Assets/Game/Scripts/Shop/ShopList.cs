using UnityEngine;

/*
* The ShopList Script holds a list of all shop items inside a scriptable object
*/

[CreateAssetMenu(fileName = "Shop", menuName = "ScriptableObjects/Shop")]
public class ShopList : ScriptableObject
{
    public ShopItems[] shopItems;
}

public enum ItemType
{
    colour,
    character

}

[System.Serializable]
public class ShopItems
{
    public string itemID;
    public ItemType itemType;
    public int cost;
    public string itemName;
    public Sprite itemImage;
    [Header("Type - Colour")]
    public Color colour;
    [Header("Type - Character")]
    public Mesh mesh;
    public Material material;
}
