using UnityEngine;
using UnityEngine.EventSystems;

/*
* The ShopManager script handles buying shop items and saving them to player prefs
*/

public class ShopManager : MonoBehaviour
{
    UpgradeManager upgradeManagerScript;
    ScoreManager scoreManagerScript;
    ShopList shopList;
    public GameObject openedShopPage;
    SkinnedMeshRenderer characterMesh;
    private AudioSource audioSource;
    public AudioClip noMoneySFX;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        characterMesh = GameObject.Find("Throwable Character").GetComponentInChildren<SkinnedMeshRenderer>();
        upgradeManagerScript = GameObject.Find("Upgrade Manager").GetComponent<UpgradeManager>();
        scoreManagerScript = GameObject.Find("Score Manager").GetComponent<ScoreManager>();
        shopList = Resources.Load<ShopList>("Shop");
        // set the characters mesh and material to the same mesh and material used before the level was restarted
        // this only works during gameplay and wont persist when exiting and reloading the game
        if(upgradeManagerScript.currentCharacterMaterial != null) characterMesh.sharedMesh = upgradeManagerScript.currentCharacterMesh;
        if(upgradeManagerScript.currentCharacterMaterial != null) characterMesh.material = upgradeManagerScript.currentCharacterMaterial;
        
        LoadItems();
    }

    public void BuyItem(string ID)
    {

        foreach (var item in shopList.shopItems)
        {
            // check through all of the items in the shop lift
            if(item.itemID == ID)
            {
                Debug.Log("Attempted to buy item " + item.itemID);
                if(PlayerPrefs.GetInt(item.itemID,0) == 1)
                {
                    Debug.Log("Item already purchased");
                    // add swapping to this time here EG. swap colours of stairs

                    if(item.itemType == ItemType.colour)
                    {
                        upgradeManagerScript.currentColour = item.colour;
                    }
                    if(item.itemType == ItemType.character)
                    {
                        characterMesh.sharedMesh = item.mesh;
                        characterMesh.material = item.material;
                        Debug.Log("Applied mesh " + ID);
                    }
                    return;
                }

                if(item.cost <= scoreManagerScript.totalMoney)
                {
                    scoreManagerScript.totalMoney -= item.cost;

                    SaveItem(ID);
                    Debug.Log(ID +" Item Purchased");
                    // play purchased audio
                    audioSource.PlayOneShot(audioSource.clip);
                    if(item.itemType == ItemType.colour)
                    {
                        upgradeManagerScript.currentColour = item.colour;
                    }
                    if(item.itemType == ItemType.character)
                    {
                        characterMesh.sharedMesh = item.mesh;
                        characterMesh.material = item.material;

                        upgradeManagerScript.currentCharacterMesh = item.mesh;
                        upgradeManagerScript.currentCharacterMaterial = item.material;
                        Debug.Log("Applied mesh " + ID);
                    }
                    item.cost = 0;
                    EventSystem.current.currentSelectedGameObject.transform.parent.GetComponent<ShopItem>().RefreshPrice();
                }
                else
                {
                    Debug.Log("not enough money to buy item " + item.itemID);
                    // play no money audio sound
                    audioSource.PlayOneShot(noMoneySFX);
                }
            }
            else
            {
                Debug.Log("Item " + ID + " not found");
            }
        }
    }

    private void SaveItem(string ID)
    {
        PlayerPrefs.SetInt(ID,1);
    }

    private void LoadItems()
    {
        foreach (var item in shopList.shopItems)
        {
            if(PlayerPrefs.GetInt(item.itemID,0) == 1)
            {
                //item already unlocked
                item.cost = 0;
            }
        }
    }

    public void ChangeShopScreen(GameObject obj)
    {
        // if the object panel is already open dont do anything
        if(obj == openedShopPage)
            return;

        obj.SetActive(true);
        openedShopPage.SetActive(false);
        openedShopPage = obj;
    }
}
