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
        private UIElementPoolObjectLoader uiElementPoolObjectLoader;
        private StandardGameObjectPoolObjectLoader standardGameObjectPoolObject;
        private ParticleAndVFXPoolObjectLoader particleAndVFXPoolObjectLoader;

        public UIElementPoolObjectLoader _GetUIElementPoolObjectLoader
        {
            get
            {
                if (null == uiElementPoolObjectLoader)
                {
                    GameObject obj = Instantiate(Resources.Load<GameObject>("UIElementPoolObjectLoader"));
                    uiElementPoolObjectLoader = obj.GetComponent<UIElementPoolObjectLoader>();
                }
                return uiElementPoolObjectLoader;
            }
        }

        public StandardGameObjectPoolObjectLoader _GetStandardGameObjectPoolLoader
        {
            get
            {
                if (null == standardGameObjectPoolObject)
                {
                    GameObject obj = Instantiate(Resources.Load<GameObject>("StandardGameObjectPoolLoader"));
                    standardGameObjectPoolObject = obj.GetComponent<StandardGameObjectPoolObjectLoader>();
                }
                return standardGameObjectPoolObject;
            }
        }

        public ParticleAndVFXPoolObjectLoader _GetParticleAndVFXPoolLoader
        {
            get
            {
                if (null == particleAndVFXPoolObjectLoader)
                {
                    GameObject obj = Instantiate(Resources.Load<GameObject>("ParticleAndVFXPoolObjectLoader"));
                    particleAndVFXPoolObjectLoader = obj.GetComponent<ParticleAndVFXPoolObjectLoader>();
                }
                return particleAndVFXPoolObjectLoader;
            }
        }
    }
}
