using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;

namespace IndieGamePoolingSystem
{

    public enum _EParticleAndVFXPoolType
    {
        None,
        Blood_Hit_Effect
    }

    public abstract class PoolObjectBase<TClass, TEnum> : MonoBehaviour
    {
        protected Dictionary<Character, Dictionary<TEnum, Queue<GameObject>>> keyValuePairs = new Dictionary<Character, Dictionary<TEnum, Queue<GameObject>>>();

        protected virtual void _SetUpPool(Character character, TEnum secondKeyReference, int maxPoolObject)
        {
            if (!keyValuePairs.TryGetValue(character, out Dictionary<TEnum, Queue<GameObject>> queues))
            {
                queues = new Dictionary<TEnum, Queue<GameObject>>();
                keyValuePairs[character] = queues;
            }

            if (!queues.TryGetValue(secondKeyReference, out Queue<GameObject> pools))
            {
                pools = new Queue<GameObject>();

                for (int i = 0; i < maxPoolObject; i++)
                {
                    GameObject obj = Instantiate(Resources.Load<GameObject>(secondKeyReference.ToString()));
                    pools.Enqueue(obj);
                    obj.SetActive(false);
                }

                queues[secondKeyReference] = pools;
            }
        }

        public virtual GameObject _GetPool(Character character, TEnum secondKeyReference, int maxPoolObject)
        {
            _SetUpPool(character, secondKeyReference, maxPoolObject);

            Queue<GameObject> pool = keyValuePairs[character][secondKeyReference];

            if (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                obj.SetActive(true);
                return obj;
            }
            return null;
        }

        public abstract void _ReturnPool(Character character, TClass poolObject);
    }
}

