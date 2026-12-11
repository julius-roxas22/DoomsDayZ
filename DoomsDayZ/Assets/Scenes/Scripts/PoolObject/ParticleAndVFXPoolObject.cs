using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;
using IndieGameCharacterControllerSystem;

namespace IndieGamePoolingSystem
{
    public class ParticleAndVFXPoolObject : MonoBehaviour
    {
        public _EParticleAndVFXPoolType _PoolType;
        [SerializeField] private float timing;
        private Coroutine routine;

        public void _ScheduleTurnOff(Character character)
        {
            if (null != routine)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(scheduleReturnPool(character));
        }

        private IEnumerator scheduleReturnPool(Character character)
        {
            yield return new WaitForSeconds(timing);
            PoolObjectManager._GetInstance._GetParticleAndVFXPoolLoader._ReturnPool(character, this);
        }
    }
}