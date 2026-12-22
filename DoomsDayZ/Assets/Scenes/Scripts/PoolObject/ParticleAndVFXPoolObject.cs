using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;
using IndieGameCharacterControllerSystem;

namespace IndieGamePoolingSystem
{
    //TODO: bug still active?
    public class ParticleAndVFXPoolObject : MonoBehaviour
    {
        public _EParticleAndVFXPoolType _PoolType;
        // [SerializeField] private float timing;
        private Coroutine routine;

        public void _ScheduleTurnOff(Character character, float durationTurnedOff)
        {
            if (null != routine)
            {
                StopCoroutine(routine);
            }

            routine = StartCoroutine(scheduleReturnPool(character, durationTurnedOff));
        }

        private IEnumerator scheduleReturnPool(Character character, float durationTurnedOff)
        {
            yield return new WaitForSeconds(durationTurnedOff);
            PoolObjectManager._GetInstance._GetParticleAndVFXPoolLoader._ReturnPool(character, this);
        }
    }
}