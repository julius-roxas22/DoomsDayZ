using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;
using IndieGameCharacterControllerSystem;

//this script is a base class; shared both item and character, use it into UI panel
namespace IndieGameUISystem
{
    public enum _ECanvasContainerType
    {
        None,
        CharacterCanvas,
        WeaponCanvas,
    }

    public abstract class CanvasContainerBase : MonoBehaviour
    {
        public _ECanvasContainerType _CanvasContainerType;

        protected virtual void Awake()
        {
            // check if there is a game ui object in the scene, to prevent error when start game
            //temporary remove this line of code
            if (null != GameManager._GetInstance._GetGameUI())
            {
                GameManager._GetInstance._GetGameUI()._AddDicCanvasContainer(this);
            }
        }

        protected virtual void Update()
        {
            Vector3 direction = CameraManager._GetInstance._Cam.transform.position - transform.position;
            direction.x = 0f;
            transform.rotation = Quaternion.LookRotation(-direction);
        }
    }
}