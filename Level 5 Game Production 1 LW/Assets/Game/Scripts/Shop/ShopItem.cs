using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopItem : MonoBehaviour
{
    public String ID;
    ShopList shopList;
    // Start is called before the first frame update
    void Start()
    {
        shopList = Resources.Load<ShopList>("Shop");
        RefreshPrice();
        
    }

    public void RefreshPrice()
    {
        foreach (var item in shopList.shopItems)
        {
            if(item.itemID == ID)
            {
                transform.Find("Image").GetComponent<Image>().sprite = item.itemImage;
                if(item.cost == 0)
                {
                    transform.Find("Cost").GetComponent<TMP_Text>().SetText("Owned");

                }
                else
                {
                    transform.Find("Cost").GetComponent<TMP_Text>().SetText("$ " + item.cost.ToString());
                }
            }
        }
    }

}
