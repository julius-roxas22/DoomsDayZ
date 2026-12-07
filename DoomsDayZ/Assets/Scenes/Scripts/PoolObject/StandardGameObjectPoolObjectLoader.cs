using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;
using IndieGamePoolingSystem;

namespace IndieGameManagersSystem
{
    public enum _EStandardGameObjectPoolType
    {
        None,
        AttackInfo,
        HeavyObject
    }

    public class StandardGameObjectPoolObjectLoader : PoolObjectBase<StandardGameObjectPoolObject , _EStandardGameObjectPoolType>
    {
        public override void _ReturnPool(Character character, StandardGameObjectPoolObject poolObject)
        {
            poolObjectTree[character][poolObject._PoolType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }

        public override void _ReturnPool(StandardGameObjectPoolObject poolObject)
        {

        }
    }
}