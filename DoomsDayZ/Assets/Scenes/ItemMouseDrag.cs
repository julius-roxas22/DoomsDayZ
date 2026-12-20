using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;

//this script will attached every item selected to rotate in different angle
public class ItemMouseDrag : MonoBehaviour
{
    public GameObject _ItemWrapper;
    private float mouseX;
    private float mouseY;
    [SerializeField] private float sensitivity = 3f;

    private void OnMouseDrag()
    {
        mouseX = Input.GetAxis("Mouse X") * sensitivity;
        mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        _ItemWrapper.transform.Rotate(Vector3.down, mouseX, Space.World);
        _ItemWrapper.transform.Rotate(Vector3.right, mouseY, Space.World);
    }

    private void LateUpdate()
    {
        transform.localPosition = new Vector3(0f, -0.3f, 0f);
        transform.localRotation = Quaternion.identity;
    }
}
