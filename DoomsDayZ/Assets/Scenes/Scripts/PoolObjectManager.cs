using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using IndieGameAttackSystem;
using IndieGameCharacterControllerSystem;
using IndieGameUISystem;

namespace IndieGameManagersSystem
{
    public enum _EProjectileType
    {
        AttackInfo,
        Rock,
        BottomTextUI,
    }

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
        private Dictionary<Character, Dictionary<_EProjectileType, Queue<GameObject>>> dicPoolProjectileTypes = new Dictionary<Character, Dictionary<_EProjectileType, Queue<GameObject>>>();
        private Dictionary<_EProjectileType, Queue<GameObject>> dicPoolObjects = new Dictionary<_EProjectileType, Queue<GameObject>>(); //simple pool object

        private void setUpPool(Character character)
        {
            if (!dicPoolProjectileTypes.ContainsKey(character))
            {
                dicPoolProjectileTypes[character] = new Dictionary<_EProjectileType, Queue<GameObject>>();
            }

            _EProjectileType[] arr = Enum.GetValues(typeof(_EProjectileType)) as _EProjectileType[];

            foreach (_EProjectileType proc in arr)
            {
                if (!dicPoolProjectileTypes[character].ContainsKey(proc))
                {
                    dicPoolProjectileTypes[character][proc] = new Queue<GameObject>();
                }
            }
        }

        public GameObject _GetProjectile(Character character, _EProjectileType procType)
        {
            setUpPool(character);
            Queue<GameObject> procList = dicPoolProjectileTypes[character][procType];

            if (procList.Count == 0)
            {
                GameObject obj = instantiatePoolObject(procType).gameObject;
                procList.Enqueue(obj);
                obj.SetActive(false);
            }

            if (procList.Count > 0)
            {
                GameObject obj = procList.Dequeue();
                obj.SetActive(true);
                return obj;
            }
            return null;
        }

        private void setUpPool(int maximumObject, _EProjectileType procType)
        {
            if (!dicPoolObjects.TryGetValue(procType, out Queue<GameObject> pools))
            {
                pools = new Queue<GameObject>();
                for (int i = 0; i < maximumObject; i++)
                {
                    PoolObject obj = instantiatePoolObject(procType);
                    obj.gameObject.SetActive(false);
                    pools.Enqueue(obj.gameObject);
                }
                dicPoolObjects[procType] = pools;
            }
        }

        public GameObject _GetProjectile(int maximumObject, _EProjectileType procType)
        {
            if (!dicPoolObjects.TryGetValue(procType, out Queue<GameObject> pools))
            {
                pools = new Queue<GameObject>();
                for (int i = 0; i < maximumObject; i++)
                {
                    PoolObject obj = instantiatePoolObject(procType);
                    obj.gameObject.SetActive(false);
                    pools.Enqueue(obj.gameObject);
                }
                dicPoolObjects[procType] = pools;
            }

            if (pools.Count > 0)
            {
                GameObject currentObj = pools.Dequeue();
                currentObj.SetActive(true);
                return currentObj;
            }

            return null;
        }

        public void _ReturnPool(PoolObject poolObject)
        {
            dicPoolObjects[poolObject._ProcType].Enqueue(poolObject.gameObject);
            poolObject.gameObject.SetActive(false);
        }

        [Obsolete("Deprecated code", true)]
        public void _ReturnPool(AttackInfo info, _EProjectileType procType)
        {
            //AttackInfo info = obj.GetComponent<AttackInfo>();
            dicPoolProjectileTypes[info._Attacker][procType].Enqueue(info.gameObject);
            info.gameObject.SetActive(false);
        }

        public void _ReturnPool(Character deployer, PoolObject poolObj)
        {
            //get the specific attacker
            //add to the queue 
            //set active to false
            dicPoolProjectileTypes[deployer][poolObj._ProcType].Enqueue(poolObj.gameObject);
            poolObj.gameObject.SetActive(false);

        }

        private PoolObject instantiatePoolObject(_EProjectileType procType)
        {
            GameObject poolGameObject = Instantiate(Resources.Load<GameObject>(procType.ToString()));
            return poolGameObject.GetComponent<PoolObject>();
        }

    }
}
