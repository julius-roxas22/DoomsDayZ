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
    public GameObject _ItemInitiated;
    public List<Item> _ItemList = new List<Item>();
    // public List<GameObject> _WrapperChildObjects = new List<GameObject>();

    private void Awake()
    {
        List<GameObject> items = GameManager._GetInstance._GetPlayerVault()._PlayerVaultData._Items;
        //if (_ItemWrapper.transform.childCount == 0)
        //{
        //    //get the first value of item to make a new one view
        //    _ItemInitiated = Instantiate(Resources.Load<GameObject>(items[0].name));
        //    _SetPosition(_ItemInitiated);
        //}

        for (int i = 0; i < items.Count; i++)//instantiate item list in item button list
        {
            GameObject itemObject = Instantiate(Resources.Load<GameObject>("Item"));
            itemObject.transform.SetParent(transform);
            Item item = itemObject.GetComponent<Item>();//get the item script to assign the following variables
            item._WeaponData = items[i].GetComponent<WeaponMelee>()._WeaponMeleeData;
            item._ItemImageSprite.sprite = item._WeaponData._WeaponSpriteImage;
            item._ItemName.text = items[i].name;
            item._ItemImageSelectedIcon.gameObject.SetActive(false);

            if (!_ItemList.Contains(item))
            {
                _ItemList.Add(item);
            }

            //instantiate every gameobject prefab and set as the position and active to false by default
            GameObject prefabObject = Instantiate(Resources.Load<GameObject>(items[i].name));
            prefabObject.SetActive(false);
            _SetPosition(prefabObject);
            //if (!_WrapperChildObjects.Contains(prefabObject))
            //{
            //    _WrapperChildObjects.Add(prefabObject);
            //}

            //instantiate item button listeners for every item object
            GameObject listenerObject = Instantiate(Resources.Load<GameObject>("ItemButtonListeners"));
            WeaponInspectItemButtonListeners listeners = listenerObject.GetComponent<WeaponInspectItemButtonListeners>();
            if (null == listeners._ItemTarget)
            {
                listeners._ItemTarget = item;
            }
            listeners._ItemButtonList = this;

            item._MyButton.onClick.AddListener(listeners._OnButtonClick);
        }

        //set the random item visible at the very first time
        int randIndex = Random.Range(0, _ItemWrapper.transform.childCount);
        _ItemInitiated = _ItemWrapper.transform.GetChild(randIndex).gameObject;
        _ItemInitiated.SetActive(true);
        _ItemList[randIndex]._ItemImageSelectedIcon.gameObject.SetActive(true);
    }

    public Item _ItemListIndex(GameObject obj)
    {
        Item targetIndex = null;
        if (_ItemList.Count == 0)
        {
            return targetIndex;
        }

        for (int i = 0; i < _ItemList.Count; i++)
        {
            if (obj == _ItemList[i]._WeaponData._WeaponObjectPrefab)
            {
                targetIndex = _ItemList[i];
            }
        }

        return targetIndex;
    }

    public int _ItemWrapperChildIndex(GameObject obj)
    {
        int targetIndex = 0;
        if (_ItemWrapper.transform.childCount == 0)
        {
            return targetIndex;
        }

        for (int i = 0; i < _ItemWrapper.transform.childCount; i++)
        {
            if (obj == _ItemWrapper.transform.GetChild(i).gameObject)
            {
                targetIndex = i;
            }
        }

        return targetIndex;
    }

    //reusable method
    public void _SetPosition(GameObject obj)
    {
        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb.useGravity)
        {
            rb.useGravity = false;//disable the gravity of the item
        }

        obj.transform.parent = _ItemWrapper.transform;//set as a child object
        obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity); //reset position and rotation
        obj.transform.localPosition = new Vector3(0f, -0.3f, 0f);//set new position
        if (null == obj.GetComponent<ItemMouseDrag>())//add item mouse drag script as a compnenent when doesnt have yet
        {
            ItemMouseDrag mouseDrag = obj.AddComponent<ItemMouseDrag>();
            mouseDrag._ItemWrapper = _ItemWrapper;
        }
    }
}
