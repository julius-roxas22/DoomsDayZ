using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IndieGameUISystem
{
    public class WeaponInspectItemButtonListeners : MonoBehaviour
    {
        public Item _ItemTarget;
        public ItemButtonList _ItemButtonList;

        public void _OnButtonClick()
        {
            if (_ItemTarget == _ItemButtonList._CurrentItemActive)
            {
                return;
            }

            GameObject currentActive = _ItemButtonList._CurrentObjectActive; // get the current to disable
            int childIndex = _ItemButtonList._GetChildIndexItemWrapper(_ItemTarget._WeaponData._WeaponObjectPrefab); // get child index of item clone object
            _ItemButtonList._CurrentObjectActive = _ItemButtonList._ItemWrapper.transform.GetChild(childIndex).gameObject; // set new active item
            currentActive.SetActive(false);//disable the last item
            _ItemButtonList._CurrentObjectActive.SetActive(true);//enable the new item
            _ItemTarget._ItemImageSelectedIcon.gameObject.SetActive(true);//enable the new item icon selected

            //get the last item and disable
            Item current = _ItemButtonList._CurrentItemActive;
            _ItemButtonList._CurrentItemActive = _ItemTarget;
            current._ItemImageSelectedIcon.gameObject.SetActive(false);
            _ItemButtonList._ResetItemWrapperTransform();//reset the transform of the item wrapper
                                                         // Debug.Log(_ItemTarget._WeaponData._WeaponObjectPrefab + " selected");
        }
    }
}