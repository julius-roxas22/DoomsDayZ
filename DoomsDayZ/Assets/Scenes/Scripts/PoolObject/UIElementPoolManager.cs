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

    public class UIElementPoolManager : Singleton<UIElementPoolManager>
    {
        private Dictionary<Character, Dictionary<_EUIElementPoolType, Queue<GameObject>>> poolObjects = new Dictionary<Character, Dictionary<_EUIElementPoolType, Queue<GameObject>>>();

        private void _SetupPool(Character character, _EUIElementPoolType poolType, int maxObject)
        {
            if (!poolObjects.TryGetValue(character, out Dictionary<_EUIElementPoolType, Queue<GameObject>> pools))
            {
                pools = new Dictionary<_EUIElementPoolType, Queue<GameObject>>();
                poolObjects[character] = pools;
            }

            if (!pools.TryGetValue(poolType, out Queue<GameObject> queues))
            {
                queues = new Queue<GameObject>();
                for (int i = 0; i < maxObject; i++)
                {
                    GameObject obj = instantiatePrefab(poolType);
                    queues.Enqueue(obj);
                    obj.SetActive(false);
                }
                pools[poolType] = queues;
            }
        }

        public GameObject _GetPool(Character character, _EUIElementPoolType poolType, int maxObject)
        {
            _SetupPool(character, poolType, maxObject);

            Queue<GameObject> queues = poolObjects[character][poolType];

            if (queues.Count > 0)
            {
                GameObject obj = queues.Dequeue();
                obj.SetActive(true);
                return obj;
            }

            return null;
        }

        public void _ReturnPool(Character character, UIElementPoolObject poolObject)
        {
            poolObjects[character][poolObject._PoolType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }

        private GameObject instantiatePrefab(_EUIElementPoolType poolType)
        {
            return Instantiate(Resources.Load<GameObject>(poolType.ToString()));
        }
    }
}


