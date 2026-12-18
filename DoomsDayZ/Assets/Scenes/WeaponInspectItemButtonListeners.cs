using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponInspectItemButtonListeners : MonoBehaviour
{
    public Item _ItemTarget;
    public ItemButtonList _ItemButtonList;

    public void _OnButtonClick()
    {
        if (!checkEverything)//add some guards here
        {
            return;
        }

        //GameObject oldItemInitiated = _ItemButtonList._ItemInitiated;
        //int newItemInitiated = _ItemButtonList._ItemWrapperChildIndex(_ItemTarget._WeaponData._WeaponObjectPrefab);
        //_ItemButtonList._ItemInitiated = _ItemButtonList._ItemWrapper.transform.GetChild(newItemInitiated).gameObject;
        //_ItemButtonList._SetPosition(_ItemButtonList._ItemInitiated);
        //_ItemButtonList._ItemInitiated.SetActive(true);
        //_ItemTarget._ItemImageSelectedIcon.gameObject.SetActive(true);
        //oldItemInitiated.SetActive(false);
        //_ItemButtonList._ItemListIndex(oldItemInitiated)._ItemImageSelectedIcon.gameObject.SetActive(false);
       // Debug.Log("Current Selected Active " + _ItemTarget._WeaponData._WeaponObjectPrefab.name);
    }

    private bool checkEverything
    {
        get
        {
            if (null == _ItemTarget)
            {
                return false;
            }

            if (_ItemButtonList._ItemWrapper.transform.childCount == 0)
            {
                return false;
            }

            //GameObject wrapperChildObj = _ItemButtonList._ItemWrapper.transform.GetChild(0).gameObject;

            //if (wrapperChildObj == _ItemTarget._WeaponData._WeaponObjectPrefab)
            //{
            //    return false;
            //}

            return true;
        }
    }
}
