using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;
using System;

namespace IndieGamePoolingSystem
{

    public enum _EParticleAndVFXPoolType
    {
        None,
        Blood_Hit_Effect
    }

    public abstract class PoolObjectBase<TClass, TEnum> /*where TClass : class where TEnum : struct , Enum*/: MonoBehaviour where TClass : MonoBehaviour where TEnum : struct, Enum
    {
        protected Dictionary<Character, Dictionary<TEnum, Queue<GameObject>>> poolObjectTree = new Dictionary<Character, Dictionary<TEnum, Queue<GameObject>>>();
        protected Dictionary<TEnum, Queue<GameObject>> poolObject = new Dictionary<TEnum, Queue<GameObject>>();

        private void setUpPool(Character character, TEnum poolType, int maxPoolObject)
        {
            if (!poolObjectTree.TryGetValue(character, out Dictionary<TEnum, Queue<GameObject>> queues))
            {
                queues = new Dictionary<TEnum, Queue<GameObject>>();
                poolObjectTree[character] = queues;
            }

            if (!queues.TryGetValue(poolType, out Queue<GameObject> pools))
            {
                pools = new Queue<GameObject>();

                for (int i = 0; i < maxPoolObject; i++)
                {
                    GameObject obj = /*Instantiate(Resources.Load<GameObject>(poolType.ToString()));*/
                        instantiatePrefab(poolType);
                    pools.Enqueue(obj);
                    obj.SetActive(false);
                }

                queues[poolType] = pools;
            }
        }

        public virtual GameObject _GetPool(Character character, TEnum poolType, int maxPoolObject)
        {
            setUpPool(character, poolType, maxPoolObject);

            Queue<GameObject> pool = poolObjectTree[character][poolType];

            if (pool.Count > 0)
            {
                GameObject obj = pool.Dequeue();
                obj.SetActive(true);
                return obj;
            }
            return null;
        }

        private void setUpPool(int maxPoolObject, TEnum poolType)
        {
            if (!poolObject.TryGetValue(poolType, out Queue<GameObject> pools))
            {
                pools = new Queue<GameObject>();
                for (int i = 0; i < maxPoolObject; i++)
                {
                    GameObject obj = /*Instantiate(Resources.Load<GameObject>(poolType.ToString()));*/
                        instantiatePrefab(poolType);
                    pools.Enqueue(obj);
                    obj.SetActive(false);
                }

                poolObject[poolType] = pools;
            }
        }

        public virtual GameObject _GetPool(int maxPoolObject, TEnum poolType)
        {
            setUpPool(maxPoolObject, poolType);

            Queue<GameObject> pools = poolObject[poolType];

            if (pools.Count > 0)
            {
                GameObject obj = pools.Dequeue();
                obj.SetActive(true);
                return obj;
            }
            return null;
        }

        public abstract void _ReturnPool(TClass poolObject);

        public abstract void _ReturnPool(Character character, TClass poolObject);

        private GameObject instantiatePrefab(TEnum poolType)
        {
            return Instantiate(Resources.Load<GameObject>(poolType.ToString()));
        }
    }
}

