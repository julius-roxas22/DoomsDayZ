using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using IndieGameAttackSystem;
using IndieGameCharacterControllerSystem;
using IndieGameUISystem;
using IndieGamePoolingSystem;

namespace IndieGameManagersSystem
{
    public enum _EPoolType
    {
        AttackInfo,
        Rock,
        BottomTextUI,
        CharacterCanvasTextRootUI
    }

    //[Obsolete("Deprecated code", true)]
    //TODO: separate every related pool object to be better structure
    public class PoolObjectManager : Singleton<PoolObjectManager>
    {
        #region old pool system
        //private Dictionary<_EProjectileType, List<GameObject>> poolDictionary = new Dictionary<_EProjectileType, List<GameObject>>();

        //private void setup()
        //{
        //    _EProjectileType[] arr = Enum.GetValues(typeof(_EProjectileType)) as _EProjectileType[];

        //    foreach (_EProjectileType p in arr)
        //    {
        //        if (!poolDictionary.ContainsKey(p))
        //        {
        //            poolDictionary.Add(p, new List<GameObject>());
        //        }
        //    }
        //}

        //public GameObject _GetObject(_EProjectileType poolType)
        //{
        //    if (poolDictionary.Count == 0)
        //    {
        //        setup();
        //    }

        //    List<GameObject> list = poolDictionary[poolType];

        //    GameObject obj = null;

        //    if (list.Count > 0)
        //    {
        //        obj = list[0];
        //        list.RemoveAt(0);
        //    }
        //    else
        //    {
        //        obj = PoolObjectLoader._InstantitiatePoolPrefab(poolType).gameObject;
        //    }
        //    return obj;
        //}

        //public void _AddObject(PoolObject poolObj)
        //{
        //    List<GameObject> list = poolDictionary[poolObj._ProjectileType];
        //    list.Add(poolObj.gameObject);
        //    poolObj.gameObject.SetActive(false);
        //}
        #endregion
        //example format of pooling system
        //character1:{
        //          projectileAttackInfo:{
        //                      Queues:{
        //                              punch, melee_weapon, kick, throw_heavy_weapon
        //                      }
        //          }
        //}

        private UIElementPoolManager uiElementPoolObjectLoader;

        public UIElementPoolManager _GetUIElementPoolLoader()
        {
            if (null == uiElementPoolObjectLoader)
            {
                GameObject obj = Instantiate(Resources.Load<GameObject>("UIElementPoolObjectLoader"));
                uiElementPoolObjectLoader = obj.GetComponent<UIElementPoolManager>();
                return uiElementPoolObjectLoader;
            }
            return null;
        }

        //private StandardGameObjectPoolObject standardGameObjectPoolObject;

        //public void _GetStandardGameObjectPoolObject(Character character, int maxObject)
        //{
        //    if (null == standardGameObjectPoolObject)
        //    {
        //        standardGameObjectPoolObject = Instantiate(Resources.Load("StandardGameObjectPoolObject", typeof(GameObject)) as GameObject).GetComponent<StandardGameObjectPoolObject>();
        //    }
        //}

        //private Dictionary<Character, Dictionary<_EPoolType, Queue<GameObject>>> dicPoolObjects = new Dictionary<Character, Dictionary<_EPoolType, Queue<GameObject>>>();
        //private Dictionary<_EPoolType, Queue<GameObject>> dicBottomUITextPoolObjects = new Dictionary<_EPoolType, Queue<GameObject>>(); //simple pool object

        //private void setUpPoolObjects(Character character, _EPoolType poolType, int maxCountPoolObject)
        //{

        //    if (!dicPoolObjects.TryGetValue(character, out Dictionary<_EPoolType, Queue<GameObject>> dicPoolType))
        //    {
        //        dicPoolType = new Dictionary<_EPoolType, Queue<GameObject>>();
        //        dicPoolObjects[character] = dicPoolType;
        //    }

        //    if (!dicPoolType.TryGetValue(poolType, out Queue<GameObject> queueObjects))
        //    {
        //        queueObjects = new Queue<GameObject>();
        //        for (int i = 0; i < maxCountPoolObject; i++)
        //        {
        //            PoolObject obj = instantiatePoolObject(poolType);
        //            obj.gameObject.SetActive(false);
        //            queueObjects.Enqueue(obj.gameObject);
        //        }
        //        dicPoolType[poolType] = queueObjects;
        //    }
        //}

        //public GameObject _GetPoolObject(Character character, _EPoolType poolType, int maxCountObject)
        //{
        //    setUpPoolObjects(character, poolType, maxCountObject);

        //    Queue<GameObject> procList = dicPoolObjects[character][poolType];

        //    if (procList.Count > 0)
        //    {
        //        GameObject obj = procList.Dequeue();
        //        obj.SetActive(true);
        //        return obj;
        //    }
        //    return null;
        //}

        //#region old code of getting pool object
        ////damage text ui pooling system
        ////public GameObject _GetPoolObject(Character character, _EPoolType poolType, int maxPoolCount)// there is a problem here
        ////{
        ////    setUpPoolObjects(character, poolType, maxPoolCount);

        ////    Queue<GameObject> procList = dicPoolObjects[character][poolType];

        ////    if (procList.Count == 0)
        ////    {
        ////        for (int i = 0; i < maxPoolCount; i++)
        ////        {
        ////            GameObject obj = instantiatePoolObject(poolType).gameObject;
        ////            procList.Enqueue(obj);
        ////            obj.SetActive(false);
        ////        }
        ////    }

        ////    if (procList.Count > 0)
        ////    {
        ////        GameObject obj = procList.Dequeue();
        ////        obj.SetActive(true);
        ////        return obj;
        ////    }
        ////    return null;
        ////}
        //#endregion

        //private void setUpBottomUITextPoolObjects(_EPoolType poolType, int maxCountObject)
        //{
        //    if (!dicBottomUITextPoolObjects.TryGetValue(poolType, out Queue<GameObject> pools))
        //    {
        //        pools = new Queue<GameObject>();
        //        for (int i = 0; i < maxCountObject; i++)
        //        {
        //            PoolObject obj = instantiatePoolObject(poolType);
        //            obj.gameObject.SetActive(false);
        //            pools.Enqueue(obj.gameObject);
        //        }
        //        dicBottomUITextPoolObjects[poolType] = pools;
        //    }
        //}

        ////this is for bottom text ui
        //public GameObject _GetPoolObject(int maxCountObject, _EPoolType poolType)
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

        //public void _ReturnPool(PoolObject poolObject)
        //{
        //    dicBottomUITextPoolObjects[poolObject._PoolType].Enqueue(poolObject.gameObject);
        //    poolObject.gameObject.SetActive(false);
        //}

        //#region deperecated code return to pool
        //[Obsolete("Deprecated code", true)]
        //public void _ReturnPool(AttackInfo info, _EPoolType procType)
        //{
        //    //AttackInfo info = obj.GetComponent<AttackInfo>();
        //    dicPoolObjects[info._Attacker][procType].Enqueue(info.gameObject);
        //    info.gameObject.SetActive(false);
        //}
        //#endregion

        ////return the object back to pool w/ specific owner and object type
        //public void _ReturnPool(Character owner, PoolObject poolObj)
        //{
        //    dicPoolObjects[owner][poolObj._PoolType].Enqueue(poolObj.gameObject);
        //    poolObj.gameObject.SetActive(false);
        //}

        //private PoolObject instantiatePoolObject(_EPoolType procType)
        //{
        //    GameObject poolGameObject = Instantiate(Resources.Load<GameObject>(procType.ToString()));
        //    return poolGameObject.GetComponent<PoolObject>();
        //}


    }
}
