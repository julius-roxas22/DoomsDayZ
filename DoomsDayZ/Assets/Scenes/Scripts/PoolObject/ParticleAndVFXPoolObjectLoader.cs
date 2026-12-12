using IndieGameCharacterControllerSystem;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace IndieGamePoolingSystem
{
    public enum _EParticleAndVFXPoolType
    {
        None,
        Blood_Hit_Effect,
        Blood_Splatter,
    }

    public class ParticleAndVFXPoolObjectLoader : PoolObjectBase<ParticleAndVFXPoolObject, _EParticleAndVFXPoolType>
    {
        public override void _ReturnPool(Character character, ParticleAndVFXPoolObject poolObject)
        {
            poolObjectTree[character][poolObject._PoolType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }

        public override void _ReturnPool(ParticleAndVFXPoolObject poolObject)
        {

        }
    }
}