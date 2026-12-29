using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameInventorySystem;
using IndieGameManagersSystem;
using IndieGameCharacterControllerSystem;

namespace IndieGameUISystem
{
    //TODO: item hotbars already held when player vault has item
    public class ItemHotBarContainer : MonoBehaviour
    {
        public List<ItemSlotContainer> _ItemSlotContainerList = new List<ItemSlotContainer>();
        public ItemSlotContainer _ActivatedItemSlotContainer;
        public int _SlotIndex = -2;

        [SerializeField] private ItemSlotContainer firstItemSlot;
        [SerializeField] private ItemSlotContainer lastItemSlot;

        private PlayerVault playerVault;

        private void Awake()
        {
            if (null == playerVault)
            {
                playerVault = GameManager._GetInstance._GetPlayerVault();
            }

            if (playerVault._PlayerVaultData._Items.Count > 0)
            {
                foreach (GameObject obj in playerVault._PlayerVaultData._Items)
                {
                    playerVault._Items.Add(obj);
                    Debug.Log(obj.name + " added into list of player vault");
                }
                Debug.Log("Playervaultdata has item");
            }

            if (playerVault._Items.Count > 0)
            {
                foreach (GameObject obj in playerVault._Items)
                {
                    _SetItemHeld(obj);
                    Debug.Log("Set the item held " + obj.name);
                }
                Debug.Log("player vault has data now");
            }
        }

        //check every item slot if full
        public bool _IsItemSlotIsFull
        {
            get
            {
                for (int i = 0; i < _ItemSlotContainerList.Count; i++)
                {
                    if (!_ItemSlotContainerList[i]._HasHeldItem)
                    {
                        return false;
                    }
                }
                return true;
            }
        }

        public bool _CheckItemHeld() //check the slot container if does have item held
        {
            ItemSlotContainer container = _ItemSlotContainerList[_SlotIndex];
            _ActivatedItemSlotContainer = container;
            if (container._HasHeldItem)
            {
                if (null == firstItemSlot && null == lastItemSlot)
                {
                    firstItemSlot = container;
                    lastItemSlot = container;
                    container._ItemActiveHightLight.gameObject.SetActive(true);
                }
                else
                {
                    lastItemSlot = firstItemSlot;
                    firstItemSlot = container;
                    lastItemSlot._ItemActiveHightLight.gameObject.SetActive(false);
                    firstItemSlot._ItemActiveHightLight.gameObject.SetActive(true);
                }
                return true;
            }
            return false;
        }

        //switching item without animation happens
        public void _SwitchItem(Character character)
        {
            if (_SlotIndex == -2) return;

            //set those position and transform
            //last item slot goes to player vault
            //first item slot goes to player
            GameObject first = firstItemSlot._ItemObjectPrefab;
            GameObject last = lastItemSlot._ItemObjectPrefab;

            playerVault._SetAsChildPosition(last);
            playerVault._SetWeaponPosition(character, first, "WeaponSlot");
            _SlotIndex = -2;//back to default index of hot bar slot
        }

        public void _SetItemHeld(GameObject obj)
        {
            ItemSlotContainer container = getSlotContainerHasntHeldItem;
            WeaponMelee melee = obj.GetComponent<WeaponMelee>();
            WeaponMeleeData weaponMeleeData = melee._WeaponMeleeData;
            container._ItemImage.sprite = weaponMeleeData._WeaponSpriteImage;
            container._WeaponMeleeData = weaponMeleeData;
            container._ItemObjectPrefab = obj;
            container._HasHeldItem = true;
        }

        private ItemSlotContainer getSlotContainerHasntHeldItem // get the slot container is not already held item
        {
            get
            {
                foreach (ItemSlotContainer c in _ItemSlotContainerList)
                {
                    if (!c._HasHeldItem)
                    {
                        return c;
                    }
                }
                return null;
            }
        }

        public void _SetSlotActiveDefault(Character character)
        {
            if (null != character._WeaponOnHand && null != _ActivatedItemSlotContainer)
            {
                character._WeaponOnHand = null;
                _ActivatedItemSlotContainer._ItemActiveHightLight.gameObject.SetActive(false);
                _ActivatedItemSlotContainer = null;
                _SlotIndex = -2;
            }
        }

        public void _UpdateSlotContainer(GameObject item)
        {
            foreach (ItemSlotContainer slot in _ItemSlotContainerList)
            {
                if (slot._ItemObjectPrefab == item && slot._HasHeldItem)
                {
                    slot._WeaponMeleeData = null;
                    slot._ItemImage.sprite = null;
                    slot._HasHeldItem = false;
                    slot._ItemObjectPrefab = null;
                    slot._ItemActiveHightLight.gameObject.SetActive(false);
                }
            }
        }

        public void _ResetSlotContainer()
        {
            ItemSlotContainer container = _ActivatedItemSlotContainer;
            container._WeaponMeleeData = null;
            container._ItemImage.sprite = null;
            container._HasHeldItem = false;
            container._ItemObjectPrefab = null;
            container._ItemActiveHightLight.gameObject.SetActive(false);
        }
    }
}
