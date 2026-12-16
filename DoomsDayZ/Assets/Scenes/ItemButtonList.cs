using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;
using IndieGameInventorySystem;

//instantiate item depends on the data of the player vault that contains button itself
//instantiate also itembtnlisteners
//each item attached the button listeners
public class ItemButtonList : MonoBehaviour
{
    public List<Item> _Items = new List<Item>();
    public List<WeaponInspectItemButtonListeners> _ButtonListeners = new List<WeaponInspectItemButtonListeners>();

    private void Awake()
    {
        List<GameObject> items = GameManager._GetInstance._GetPlayerVault()._PlayerVaultData._Items;

        for (int i = 0; i < items.Count; i++)
        {
            GameObject itemObject = Instantiate(Resources.Load<GameObject>("Item"));
            itemObject.transform.parent = transform;//set the object as a child object of button list
            //itemObject.transform.SetParent(transform);
            Item item = itemObject.GetComponent<Item>();//get the item script to assign the following variables
            item._WeaponData = items[i].GetComponent<WeaponMelee>()._WeaponMeleeData;
            item._ItemImageSprite.sprite = item._WeaponData._WeaponSpriteImage;

            //GameObject listenerObject = Instantiate(Resources.Load<GameObject>("ItemButtonListeners"));
        }

        //Item[] items = GetComponentsInChildren<Item>();
        //foreach (Item item in items)
        //{
        //    if (!_Items.Contains(item))
        //    {
        //        _Items.Add(item);
        //    }
        //}
    }
}
