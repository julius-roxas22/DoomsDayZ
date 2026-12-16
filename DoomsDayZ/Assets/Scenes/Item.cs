using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using IndieGameInventorySystem;

public class Item : MonoBehaviour
{
    public Button _MyButton;// get component then assigned value programmatically
    public Image _ItemImageSprite;// get component then assigned value programmatically
    public WeaponMeleeData _WeaponData;// assign programmatically

    private void Awake()
    {
        _MyButton = GetComponent<Button>();
        _ItemImageSprite = GetComponent<Image>();
    }
}
