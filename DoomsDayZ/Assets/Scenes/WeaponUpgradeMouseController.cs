using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;

public class WeaponUpgradeMouseController : MonoBehaviour
{
    private Ray ray;
    private Camera cam;
    public GameObject _SelectedItem;
    private float mouseX;
    private float mouseY;
    [SerializeField] private float sensitivity;

    private void Awake()
    {
        cam = FindObjectOfType<Camera>();
    }

    private void OnMouseDrag()
    {
        mouseX = Input.GetAxis("Mouse X") * sensitivity;
        mouseY = Input.GetAxis("Mouse Y") * sensitivity;

        _SelectedItem.transform.Rotate(Vector3.down, mouseX, Space.World);
        _SelectedItem.transform.Rotate(Vector3.right, mouseY, Space.World);
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.L))
        {
            List<GameObject> list = GameManager._GetInstance._GetPlayerVault()._PlayerVaultData._Items;

            if (null != list || list.Count == 0)
            {
                foreach (GameObject o in list)
                {
                    Debug.Log("Available Items list " + o.name);
                }
            }
            else
            {
                Debug.Log("No data in the weapon manager");
            }
        }
    }

    //void Update()
    //{
    //    mouseX = Input.GetAxis("Mouse X") * sensitivity;
    //    mouseY = Input.GetAxis("Mouse Y") * sensitivity;

    //    //if (Input.GetMouseButtonDown(0))
    //    //{
    //    //    _SelectedItem.transform.Rotate()
    //    //}

    //    ray = cam.ScreenPointToRay(Input.mousePosition);

    //    if (Physics.Raycast(ray, out RaycastHit hit))
    //    {
    //        if (Input.GetMouseButtonDown(0))
    //        {
    //            _SelectedItem = hit.collider.gameObject;
    //        }
    //    }
    //    else
    //    {
    //        if (Input.GetMouseButtonUp(0))
    //        {
    //            _SelectedItem = null;
    //        }
    //    }

    //    if (null != _SelectedItem)
    //    {
    //        //_SelectedItem.transform.Rotate(-mouseY, -mouseX, 0f, Space.World);
    //        _SelectedItem.transform.Rotate(Vector3.down, mouseX, Space.World);
    //        _SelectedItem.transform.Rotate(Vector3.right, mouseY, Space.World);
    //    }
    //}
}
