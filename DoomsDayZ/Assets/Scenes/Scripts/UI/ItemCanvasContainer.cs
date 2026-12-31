using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using IndieGameManagersSystem;
using IndieGameCharacterControllerSystem;
using IndieGameInventorySystem;

namespace IndieGameUISystem
{
    public class ItemCanvasContainer : CanvasContainerBase
    {
        [SerializeField] private TMP_Text weaponNameText;
        [SerializeField] private TMP_Text weaponDamageText;
        [SerializeField] private TMP_Text weaponHandlingText;
        [SerializeReference] private GameObject itemDetailsrootParent; //manually attached

        private WeaponMelee weaponMelee;

        protected override void Awake()
        {
            base.Awake();
            weaponMelee = GetComponentInParent<WeaponMelee>();
            itemDetailsrootParent.SetActive(false);
        }

        protected override void Update()
        {
            base.Update();

            bool isShowsUpPanel = false;

            foreach (Character c in CharacterManager._GetInstance._Characters)
            {
                if (null == c._VicinityDetector._VicinityDetects)
                {
                    continue;
                }

                if (!c._SubController.enabled)
                {
                    continue;
                }

                if (c._VicinityDetector._VicinityDetects.Contains(weaponMelee.GetComponent<Collider>()))
                {
                    if (!isShowsUpPanel)
                    {
                        isShowsUpPanel = true;
                    }
                    break;
                }
            }

            if (isShowsUpPanel)
            {
                transform.position = weaponMelee.transform.position + Vector3.up * 2.1f;
                weaponNameText.SetText(weaponMelee.name);
                weaponDamageText.SetText("Damage: " + weaponMelee._WeaponMeleeData._Damage);
                weaponHandlingText.SetText("Weapon Handling: " + weaponMelee._WeaponMeleeData._WeaponHandling);
            }

            itemDetailsrootParent.SetActive(isShowsUpPanel);
        }
    }
}