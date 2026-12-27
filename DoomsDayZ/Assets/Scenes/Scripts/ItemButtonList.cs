using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;
using IndieGameInventorySystem;

//instantiate item depends on the data of the player vault that contains button itself
//instantiate also itembtnlisteners
//each item attached the button listeners

namespace IndieGameUISystem
{
    public class ItemButtonList : MonoBehaviour
    {
        public GameObject _ItemWrapper; //manually assigned
        public GameObject _CurrentObjectActive;
        public Item _CurrentItemActive;
        public List<Item> _ItemList = new List<Item>();
        [Space(17)]
        [Header("Item Wrapper Default Position and Rotation")]
        // use as default everytime item will be select; this is manually assigned
        [SerializeField] private Vector3 wrapperDefaultPosition;
        [SerializeField] private Vector3 wrapperDefaultRotation;

        private void Awake()
        {
            List<GameObject> items = GameManager._GetInstance._GetPlayerVault()._PlayerVaultData._Items;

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

            //set visible item in first index
            if (_ItemWrapper.transform.childCount > 0)
            {
                //int randIndex = Random.Range(0, _ItemWrapper.transform.childCount);
                //_CurrentObjectActive = _ItemWrapper.transform.GetChild(randIndex).gameObject;
                //_CurrentObjectActive.SetActive(true);
                //Item currentItem = _ItemList[randIndex]/*._ItemImageSelectedIcon.gameObject.SetActive(true)*/;
                //_CurrentItemActive = currentItem;
                //currentItem._ItemImageSelectedIcon.gameObject.SetActive(true);

                Item firstSelectedItem = _ItemList[0];
                firstSelectedItem._ItemImageSelectedIcon.gameObject.SetActive(true);
                _CurrentItemActive = firstSelectedItem;
                _CurrentObjectActive = _ItemWrapper.transform.GetChild(0).gameObject;
                _CurrentObjectActive.SetActive(true);
                _ResetItemWrapperTransform();
            }
        }

        public Item _GetItemList(Item current)
        {
            if (_ItemList.Count == 0)
            {
                return null;
            }

            for (int i = 0; i < _ItemList.Count; i++)
            {
                if (current == _ItemList[i])
                {
                    return _ItemList[i];
                }
            }

            return null;
        }

        public int _GetChildIndexItemWrapper(GameObject current)
        {
            if (_ItemWrapper.transform.childCount == 0)
            {
                return -1;
            }

            Transform parent = _ItemWrapper.transform;

            for (int i = 0; i < parent.childCount; i++)
            {
                GameObject prefab = parent.GetChild(i).gameObject.GetComponent<WeaponMelee>()._WeaponMeleeData._WeaponObjectPrefab;
                if (current == prefab)
                {
                    return i;
                }
            }

            return -1;
        }

        //reusable method
        //default reset position
        public void _SetPosition(GameObject obj)
        {
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            if (rb.useGravity)
            {
                rb.useGravity = false;//disable the gravity of the item
            }

            obj.transform.parent = _ItemWrapper.transform;//set as a child object
            obj.transform.localPosition = Vector3.zero;
            obj.transform.localRotation = Quaternion.identity;
            if (null == obj.GetComponent<ItemMouseDrag>())//add item mouse drag script as a compnenent when doesnt have yet
            {
                ItemMouseDrag mouseDrag = obj.AddComponent<ItemMouseDrag>();
                mouseDrag._ItemWrapper = _ItemWrapper;
            }
        }

        public void _ResetItemWrapperTransform()
        {
            _ItemWrapper.transform.position = wrapperDefaultPosition;
            _ItemWrapper.transform.rotation = Quaternion.Euler(wrapperDefaultRotation);
        }
    }
}