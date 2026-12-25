using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IndieGameInventorySystem;

namespace IndieGameUISystem
{
    public class Item : MonoBehaviour
    {
        public Button _MyButton;// get component then assigned value programmatically
        public Image _ItemImageSprite;// get component then assigned value programmatically
        public WeaponMeleeData _WeaponData;// assign programmatically
        public TMP_Text _ItemName;
        public Image _ItemImageSelectedIcon;

        private void Awake()
        {
            _MyButton = GetComponent<Button>();//get by its own components because of button listeners itself
            _ItemImageSprite = transform.GetChild(0).GetComponent<Image>();
            _ItemImageSelectedIcon = transform.GetChild(1).GetComponent<Image>();
            _ItemName = transform.GetChild(2).GetComponent<TMP_Text>();
        }
    }
}