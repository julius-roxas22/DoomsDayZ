using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using IndieGameManagersSystem;
using IndieGameUISystem;
using IndieGamePoolingSystem;
using IndieGameCharacterControllerSystem;

namespace IndieGameAnimationStateData
{
    //this will be assign in every UI that include in pooling system to deactivate or return into pool
    public class UIAnimState : StateMachineBehaviour
    {
        [SerializeField] private bool disableOnStart;
        [SerializeField] private bool disableOnUpdate; // if this is true you should have to assign the specific timing value
                                                       //  [SerializeField] private bool disableOnExit;

        //[SerializeField] private _EPoolType poolType;
        [SerializeField] private _EUIElementPoolType poolType;
        [Space(17)]
        [Header("OnUpdate timing to be disabled")]
        [Range(0f, .9f)]
        [SerializeField] private float timing;
        private bool isAnimated;

        public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (disableOnStart)
            {
                if (poolType == _EUIElementPoolType.CharacterCanvasTextRootUI)
                {
                    UIElementPoolObject poolObject = animator.GetComponent<UIElementPoolObject>();
                    CharacterCanvasContainer characterCanvasContainer = animator.GetComponentInParent<CharacterCanvasContainer>();
                    PoolObjectManager._GetInstance._GetUIElementPoolObjectLoader._ReturnPool(characterCanvasContainer._CharacterOwner, poolObject);
                }
                else if (poolType == _EUIElementPoolType.BottomTextUI)
                {
                    UIElementPoolObject poolObject = animator.GetComponent<UIElementPoolObject>();
                    PoolObjectManager._GetInstance._GetUIElementPoolObjectLoader._ReturnPool(poolObject);
                }
            }
            isAnimated = false;
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (disableOnUpdate)
            {
                if (stateInfo.normalizedTime >= timing && !isAnimated)
                {
                    if (poolType == _EUIElementPoolType.CharacterCanvasTextRootUI)
                    {
                        Debug.Log("inside update Return pool");
                        UIElementPoolObject poolObject = animator.GetComponent<UIElementPoolObject>();
                        CharacterCanvasContainer characterCanvasContainer = animator.GetComponentInParent<CharacterCanvasContainer>();
                        PoolObjectManager._GetInstance._GetUIElementPoolObjectLoader._ReturnPool(characterCanvasContainer._CharacterOwner, poolObject);
                    }
                    else if (poolType == _EUIElementPoolType.BottomTextUI)
                    {
                        UIElementPoolObject poolObject = animator.GetComponentInParent<UIElementPoolObject>();
                        PoolObjectManager._GetInstance._GetUIElementPoolObjectLoader._ReturnPool(poolObject);
                    }
                    isAnimated = true;
                }
            }
        }

        //public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        //{
        //    Debug.Log(animator.name + " exit");
        //    if (disableOnExit)
        //    {
        //        PoolObjectManager._GetInstance._ReturnPool(animator.GetComponentInParent<PoolObject>());
        //        //Destroy(animator.gameObject);
        //    }
        //}
    }
}
