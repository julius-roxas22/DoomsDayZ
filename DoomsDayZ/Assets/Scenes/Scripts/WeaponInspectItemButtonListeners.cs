using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IndieGameUISystem
{
    public class WeaponInspectItemButtonListeners : MonoBehaviour
    {
        public Item _ItemTarget;
        public ItemButtonList _ItemButtonList;
        //public GameObject _SelfActive;//use to check if still active if null then it can visible

        public void _OnButtonClick()
        {
            if (!checkEverything)//add some guards here
            {
                return;
            }

            GameObject currentActive = _ItemButtonList._CurrentObjectActive; // get the current to disable
            int childIndex = _ItemButtonList._GetChildIndexItemWrapper(_ItemTarget._WeaponData._WeaponObjectPrefab); // get child index of item clone object
            _ItemButtonList._CurrentObjectActive = _ItemButtonList._ItemWrapper.transform.GetChild(childIndex).gameObject; // set new active item

            //if (null == _SelfActive)
            //{
            //    _SelfActive = _ItemButtonList._CurrentObjectActive;
            //}

            //_ItemButtonList._SetPosition(_ItemButtonList._CurrentObjectActive);
            _ItemButtonList._CurrentObjectActive.SetActive(true);
            _ItemTarget._ItemImageSelectedIcon.gameObject.SetActive(true);
            currentActive.SetActive(false);

            Item current = _ItemButtonList._CurrentItemActive;
            _ItemButtonList._CurrentItemActive = _ItemTarget;
            current._ItemImageSelectedIcon.gameObject.SetActive(false);

            _ItemButtonList._ResetItemWrapperTransform();
        }

        private bool checkEverything
        {
            get
            {
                if (null == _ItemTarget)
                {
                    return false;
                }

                //if (_ItemButtonList._ItemWrapper.transform.childCount == 0)
                //{
                //    return false;
                //}

                //TODO:cannot selected the same duplicate weapon; it should be able to select even duplicate and itembutton can click only once
                if (/*_ItemButtonList._CurrentObjectActive == _SelfActive || */_ItemTarget == _ItemButtonList._CurrentItemActive)
                {
                    return false;
                }

                return true;
            }
        }
    }
}