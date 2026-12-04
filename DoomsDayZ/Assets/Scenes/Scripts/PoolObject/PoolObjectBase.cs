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

    public abstract class PoolObjectBase<T> : MonoBehaviour
    {
        public abstract void _SetupPool(Character character, T refence, int maxObject);
        public abstract GameObject _GetPool(Character character, T refence, int maxObject);
        public abstract void _ReturnPool(Character character, T refence);

        //private Dictionary<Character, Queue<GameObject>> poolObjects = new Dictionary<Character, Queue<GameObject>>();

        //private void setupPool(Character keyReference, int maxObject)
        //{
        //    if (!poolObjects.TryGetValue(keyReference, out Queue<GameObject> queues))
        //    {
        //        queues = new Queue<GameObject>();
        //        for (int i = 0; i < maxObject; i++)
        //        {
        //            GameObject obj = instantiatePrefab("");
        //            obj.SetActive(false);
        //            queues.Enqueue(obj);
        //        }
        //        poolObjects[keyReference] = queues;
        //    }
        //}

        //public GameObject _GetPoolObject(Character keyReference, int maxObject)
        //{
        //    setupPool(keyReference, maxObject);

        //    Queue<GameObject> queues = poolObjects[keyReference];

        //    if (queues.Count > 0)
        //    {
        //        GameObject obj = queues.Dequeue();
        //        obj.SetActive(true);
        //        return obj;
        //    }
        //    return null;
        //}

        //public void _ReturnPoolObject(Character keyReference)
        //{
        //poolObjects[keyReference].Enqueue(keyReference.gameObject);
        //keyReference.gameObject.SetActive(false);
        //}

        protected GameObject _InstantiatePrefab(string prefabName)
        {
            GameObject obj = Instantiate(Resources.Load<GameObject>(prefabName));
            return obj;
        }
    }
}

