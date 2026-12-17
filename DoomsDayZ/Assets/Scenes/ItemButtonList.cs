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
    public GameObject _ItemWrapper; //manually assigned
    public List<Item> _Items = new List<Item>();
    public List<WeaponInspectItemButtonListeners> _ButtonListeners = new List<WeaponInspectItemButtonListeners>();
    public GameObject _ItemInitiated;

    private void Awake()
    {
        List<GameObject> items = GameManager._GetInstance._GetPlayerVault()._PlayerVaultData._Items;

        if (_ItemWrapper.transform.childCount == 0)
        {
            //items[i]
            //get the first value of item to make a new one view
            //disable the gravity
            _ItemInitiated = Instantiate(Resources.Load<GameObject>(items[0].name));
            _SetPosition(_ItemInitiated);
        }

        for (int i = 0; i < items.Count; i++)
        {
            GameObject itemObject = Instantiate(Resources.Load<GameObject>("Item"));
            itemObject.transform.SetParent(transform);
            Item item = itemObject.GetComponent<Item>();//get the item script to assign the following variables
            item._WeaponData = items[i].GetComponent<WeaponMelee>()._WeaponMeleeData;
            item._ItemImageSprite.sprite = item._WeaponData._WeaponSpriteImage;
            item._ItemName.text = items[i].name;
            GameObject listenerObject = Instantiate(Resources.Load<GameObject>("ItemButtonListeners"));
            WeaponInspectItemButtonListeners listeners = listenerObject.GetComponent<WeaponInspectItemButtonListeners>();
            if (null == listeners._ItemTarget)
            {
                listeners._ItemTarget = item;
            }
            listeners._ButtonList = this;
            item._MyButton.onClick.AddListener(listeners._OnButtonClick);
        }
    }

    //reusable method
    public void _SetPosition(GameObject obj)
    {
        obj.GetComponent<Rigidbody>().useGravity = false;
        obj.transform.parent = _ItemWrapper.transform;
        obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        obj.transform.localPosition = new Vector3(0f, -0.3f, 0f);
        if (null == obj.GetComponent<ItemMouseDrag>())
        {
            ItemMouseDrag mouseDrag = obj.AddComponent<ItemMouseDrag>();
            mouseDrag._ItemWrapper = _ItemWrapper;
        }
    }
}
