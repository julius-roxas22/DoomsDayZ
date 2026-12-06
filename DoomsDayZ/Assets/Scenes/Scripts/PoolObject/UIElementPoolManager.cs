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

    public class UIElementPoolManager : /*Singleton<UIElementPoolManager>*/ PoolObjectBase<UIElementPoolObject, _EUIElementPoolType>
    {
        public override void _ReturnPool(Character character, UIElementPoolObject poolObject)
        {
            keyValuePairs[character][poolObject._PoolType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }

        //private Dictionary<Character, Dictionary<_EUIElementPoolType, Queue<GameObject>>> poolObjects = new Dictionary<Character, Dictionary<_EUIElementPoolType, Queue<GameObject>>>();
        //private Dictionary<_EUIElementPoolType, Queue<GameObject>> dicBottomUITextPoolObjects = new Dictionary<_EUIElementPoolType, Queue<GameObject>>();

        //private void _SetupPool(Character character, _EUIElementPoolType poolType, int maxObject)
        //{
        //    if (!poolObjects.TryGetValue(character, out Dictionary<_EUIElementPoolType, Queue<GameObject>> pools))
        //    {
        //        pools = new Dictionary<_EUIElementPoolType, Queue<GameObject>>();
        //        poolObjects[character] = pools;
        //    }

        //    if (!pools.TryGetValue(poolType, out Queue<GameObject> queues))
        //    {
        //        queues = new Queue<GameObject>();
        //        for (int i = 0; i < maxObject; i++)
        //        {
        //            GameObject obj = instantiatePrefab(poolType);
        //            queues.Enqueue(obj);
        //            obj.SetActive(false);
        //        }
        //        pools[poolType] = queues;
        //    }
        //}

        //private void setUpBottomUITextPoolObjects(_EUIElementPoolType poolType, int maxCountObject)
        //{
        //    if (!dicBottomUITextPoolObjects.TryGetValue(poolType, out Queue<GameObject> pools))
        //    {
        //        pools = new Queue<GameObject>();
        //        for (int i = 0; i < maxCountObject; i++)
        //        {
        //            GameObject obj = instantiatePrefab(poolType);
        //            pools.Enqueue(obj);
        //            obj.SetActive(false);
        //        }
        //        dicBottomUITextPoolObjects[poolType] = pools;
        //    }
        //}

        //public GameObject _GetPoolObject(int maxCountObject, _EUIElementPoolType poolType)
        //{
        //    setUpBottomUITextPoolObjects(poolType, maxCountObject);
        //    Queue<GameObject> pools = dicBottomUITextPoolObjects[poolType];

        //    if (pools.Count > 0)
        //    {
        //        GameObject currentObj = pools.Dequeue();
        //        currentObj.SetActive(true);
        //        return currentObj;
        //    }

        //    return null;
        //}

        //public GameObject _GetPool(Character character, _EUIElementPoolType poolType, int maxObject)
        //{
        //    _SetupPool(character, poolType, maxObject);

        //    Queue<GameObject> queues = poolObjects[character][poolType];

        //    if (queues.Count > 0)
        //    {
        //        GameObject obj = queues.Dequeue();
        //        obj.SetActive(true);
        //        return obj;
        //    }

        //    return null;
        //}

        //public void _ReturnPool(UIElementPoolObject poolObject)
        //{
        //    dicBottomUITextPoolObjects[poolObject._PoolType].Enqueue(poolObject.gameObject);
        //    poolObject.gameObject.SetActive(false);
        //}

        //public void _ReturnPool(Character character, UIElementPoolObject poolObject)
        //{
        //    poolObjects[character][poolObject._PoolType].Enqueue(poolObject.gameObject);
        //    poolObject.gameObject.SetActive(false);
        //}

        //private GameObject instantiatePrefab(_EUIElementPoolType poolType)
        //{
        //    return Instantiate(Resources.Load<GameObject>(poolType.ToString()));
        //}
    }
}


