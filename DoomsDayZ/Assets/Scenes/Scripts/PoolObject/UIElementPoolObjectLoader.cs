using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;
using IndieGamePoolingSystem;

namespace IndieGameManagersSystem
{
    public enum _EUIElementPoolType
    {
        None,
        BottomTextUI,
        CharacterCanvasTextRootUI
    }

    public class UIElementPoolObjectLoader : /*Singleton<UIElementPoolManager>*/ PoolObjectBase<UIElementPoolObject, _EUIElementPoolType>
    {

        public override void _ReturnPool(UIElementPoolObject poolObject)
        {
            this.poolObject[poolObject._PoolType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }

        public override void _ReturnPool(Character character, UIElementPoolObject poolObject)
        {
            poolObjectTree[character][poolObject._PoolType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }
    }
}


