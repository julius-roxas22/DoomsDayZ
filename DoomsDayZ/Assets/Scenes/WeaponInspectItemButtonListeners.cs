using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponInspectItemButtonListeners : MonoBehaviour
{
    public Item _ItemTarget;
    public ItemButtonList _ButtonList;

    public void _OnButtonClick()
    {
        if (!checkEverything)
        {
            return;
        }
    }

    private bool checkEverything
    {
        get
        {
            if (null == _ItemTarget)
            {
                return false;
            }

            if (_ButtonList._ItemWrapper.transform.childCount == 0)
            {
                return false;
            }

            GameObject wrapperChildObj = _ButtonList._ItemWrapper.transform.GetChild(0).gameObject;

            if (wrapperChildObj == _ItemTarget._WeaponData._WeaponObjectPrefab)
            {
                return false;
            }

            return true;
        }
    }
}
