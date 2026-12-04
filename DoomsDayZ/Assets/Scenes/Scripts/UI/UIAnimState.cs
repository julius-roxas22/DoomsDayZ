using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;
using IndieGameManagersSystem;
using IndieGameUISystem;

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
                //if (poolType == _EUIElementPoolType.CharacterCanvasTextRootUI)
                //{
                //    PoolObject poolObject = animator.GetComponentInParent<PoolObject>();
                //    CharacterCanvasContainer characterCanvasContainer = animator.GetComponentInParent<CharacterCanvasContainer>();
                //    PoolObjectManager._GetInstance._ReturnPool(characterCanvasContainer._CharacterOwner, poolObject);
                //}
                //else if (poolType == _EUIElementPoolType.BottomTextUI)
                //{
                //    PoolObject poolObject = animator.GetComponentInParent<PoolObject>();
                //    PoolObjectManager._GetInstance._ReturnPool(poolObject);
                //}
            }
            isAnimated = false;
        }

        public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            if (disableOnUpdate)
            {
                //if (stateInfo.normalizedTime >= timing && !isAnimated)
                //{
                //    if (poolType == _EPoolType.CharacterCanvasTextRootUI)
                //    {
                //        PoolObject poolObject = animator.GetComponentInParent<PoolObject>();
                //        CharacterCanvasContainer characterCanvasContainer = animator.GetComponentInParent<CharacterCanvasContainer>();
                //        PoolObjectManager._GetInstance._ReturnPool(characterCanvasContainer._CharacterOwner, poolObject);
                //    }
                //    else if (poolType == _EPoolType.BottomTextUI)
                //    {
                //        PoolObject poolObject = animator.GetComponentInParent<PoolObject>();
                //        PoolObjectManager._GetInstance._ReturnPool(poolObject);
                //    }
                //    isAnimated = true;
                //}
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
