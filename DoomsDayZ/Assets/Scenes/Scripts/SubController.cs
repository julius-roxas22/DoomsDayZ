using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;

namespace IndieGameCharacterControllerSystem
{
    //associated with controller
    //this is the motor of the character to move
    public class SubController : MonoBehaviour
    {
        private Controller controller;

        private void Awake()
        {
            controller = GetComponent<Controller>();
        }

        void Update()
        {
            controller._MoveForward = VirtualInputManager._GetInstance._MoveForward;
            controller._MoveBackward = VirtualInputManager._GetInstance._MoveBackward;
            controller._MoveLeft = VirtualInputManager._GetInstance._MoveLeft;
            controller._MoveRight = VirtualInputManager._GetInstance._MoveRight;
            controller._MoveForwardLeft = VirtualInputManager._GetInstance._MoveForwardLeft;
            controller._MoveForwardRight = VirtualInputManager._GetInstance._MoveForwardRight;
            controller._MoveBackwardLeft = VirtualInputManager._GetInstance._MoveBackwardLeft;
            controller._MoveBackwardRight = VirtualInputManager._GetInstance._MoveBackwardRight;
            controller._Jump = VirtualInputManager._GetInstance._Jump;
            controller._Attack = VirtualInputManager._GetInstance._Attack;
            controller._IsGrabbingWeapon = VirtualInputManager._GetInstance._IsGrabbingWeapon;
            controller._IsDroppingWeapon = VirtualInputManager._GetInstance._IsDroppingWeapon;
            controller._IsPressedKeyR = VirtualInputManager._GetInstance._IsPressedKeyR;
            controller._IsPressedKey1 = VirtualInputManager._GetInstance._IsPressedKey1;
            controller._IsPressedKey2 = VirtualInputManager._GetInstance._IsPressedKey2;
            controller._IsPressedKey3 = VirtualInputManager._GetInstance._IsPressedKey3;
            controller._IsPressedKey4 = VirtualInputManager._GetInstance._IsPressedKey4;
            controller._IsPressKeyX = VirtualInputManager._GetInstance._DisarmWeapon;
        }
    }
}


