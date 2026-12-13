using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;
using IndieGameInventorySystem;
using IndieGameManagersSystem;

//this script is a container that handle all the data or item
namespace IndieGameUISystem
{
    public class PlayerVault : MonoBehaviour
    {
        public Character _Owner;
        //public List<GameObject> _Items = new List<GameObject>();
        public PlayerVaultData _PlayerVaultData;

        public void _AddItems(GameObject obj)
        {
            //GameObject objFromPreFab = obj.GetComponent<WeaponMelee>()._WeaponMeleeData._WeaponObject;
            if (!_PlayerVaultData._Items.Contains(obj))
            {
                _PlayerVaultData._Items.Add(obj);
                GameManager._GetInstance._GetItemHotbarContainer()._SetItemHeld(obj);//set item hotbar visible
            }
        }

        public void _RemoveItems(GameObject item)
        {
            for (int i = 0; i < _PlayerVaultData._Items.Count; i++)
            {
                if (_PlayerVaultData._Items[i] == item)
                {
                    _PlayerVaultData._Items.RemoveAt(i);
                }
            }

            GameManager._GetInstance._GetItemHotbarContainer()._UpdateSlotContainer(item);
        }

        public GameObject _GetItemByWeapon(GameObject obj)
        {
            foreach (GameObject o in _PlayerVaultData._Items)
            {
                if (o == obj)
                {
                    return o;
                }
            }
            return null;
        }

        //just temporary searching by weapon items only
        public GameObject _GetItemObject(GameObject item)
        {
            foreach (GameObject i in _PlayerVaultData._Items)
            {
                if (i == item)
                {
                    return i;
                }
            }

            return null;
        }

        public void _SetWeaponPosition(bool isEquip, Character character, GameObject weaponObject, string bodyPartName)
        {
            Transform parentTransform = character._BodyPartTransform(bodyPartName);
            WeaponMelee weaponMelee = weaponObject.GetComponent<WeaponMelee>();
            parentTransform.localPosition = weaponMelee._WeaponMeleeData._Position;
            parentTransform.localRotation = Quaternion.Euler(weaponMelee._WeaponMeleeData._Rotations);
            weaponObject.transform.parent = parentTransform;
            weaponObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            weaponObject.SetActive(true);
            weaponMelee._ResetWeaponData();
            weaponObject.GetComponent<BoxCollider>().enabled = true;

            character._IsEquiped = isEquip;
            character._CharacterRagdoll._SetupRagdollParts();
            character._WeaponOnHand = weaponObject;
            Destroy(weaponObject.GetComponent<Rigidbody>()); // to avoid conflict of the physics and gravity
        }

        public void _SetWeaponPosition(Character character, GameObject weaponObject, string bodyPartName)
        {
            Transform parentTransform = character._BodyPartTransform(bodyPartName);
            WeaponMelee weaponMelee = weaponObject.GetComponent<WeaponMelee>();
            parentTransform.localPosition = weaponMelee._WeaponMeleeData._Position;
            parentTransform.localRotation = Quaternion.Euler(weaponMelee._WeaponMeleeData._Rotations);
            weaponObject.transform.parent = parentTransform;
            weaponObject.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            weaponObject.SetActive(true);
            weaponMelee._ResetWeaponData();
            weaponObject.GetComponent<BoxCollider>().enabled = true;

            character._CharacterRagdoll._SetupRagdollParts();
            character._WeaponOnHand = weaponObject;
            Destroy(weaponObject.GetComponent<Rigidbody>()); // to avoid conflict of the physics and gravity
        }

        public void _SetAsChildPosition(GameObject obj)
        {
            obj.transform.parent = transform;
            obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            obj.GetComponent<BoxCollider>().enabled = false;
            Rigidbody rb = obj.GetComponent<Rigidbody>();
            if (null != rb)
            {
                rb.useGravity = false;
                rb.isKinematic = true;
            }
            obj.SetActive(false);
        }
    }
}
