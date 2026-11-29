using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;

namespace IndieGameKeyInputSystem
{
    public class InputSystem : MonoBehaviour
    {
        private void Update()
        {
            VirtualInputManager._GetInstance._MoveForward = Input.GetKey(KeyCode.W);
            VirtualInputManager._GetInstance._MoveBackward = Input.GetKey(KeyCode.S);
            VirtualInputManager._GetInstance._MoveLeft = Input.GetKey(KeyCode.A);
            VirtualInputManager._GetInstance._MoveRight = Input.GetKey(KeyCode.D);
            VirtualInputManager._GetInstance._MoveForwardLeft = Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.A);
            VirtualInputManager._GetInstance._MoveForwardRight = Input.GetKey(KeyCode.W) && Input.GetKey(KeyCode.D);
            VirtualInputManager._GetInstance._MoveBackwardLeft = Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.A);
            VirtualInputManager._GetInstance._MoveBackwardRight = Input.GetKey(KeyCode.S) && Input.GetKey(KeyCode.D);
            VirtualInputManager._GetInstance._Jump = Input.GetKey(KeyCode.Space);
            VirtualInputManager._GetInstance._Attack = Input.GetKey(KeyCode.Return);
            VirtualInputManager._GetInstance._IsGrabbingWeapon = Input.GetKeyDown(KeyCode.G);
            VirtualInputManager._GetInstance._IsDroppingWeapon = Input.GetKeyDown(KeyCode.F);
            VirtualInputManager._GetInstance._IsPressedKeyR = Input.GetKey(KeyCode.R);
            VirtualInputManager._GetInstance._IsPressedKey1 = Input.GetKeyDown(KeyCode.Alpha1);
            VirtualInputManager._GetInstance._IsPressedKey2 = Input.GetKeyDown(KeyCode.Alpha2);
            VirtualInputManager._GetInstance._IsPressedKey3 = Input.GetKeyDown(KeyCode.Alpha3);
            VirtualInputManager._GetInstance._IsPressedKey4 = Input.GetKeyDown(KeyCode.Alpha4);
            VirtualInputManager._GetInstance._DisarmWeapon = Input.GetKey(KeyCode.X);

            //UI Controller Key
            VirtualInputManager._GetInstance._IsPressedESC = Input.GetKeyDown(KeyCode.Escape);
        }
    }
}

