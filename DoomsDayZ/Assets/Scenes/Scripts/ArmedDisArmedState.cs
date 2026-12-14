using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;
using IndieGameManagersSystem;
using IndieGameUISystem;
using IndieGameInventorySystem;

namespace IndieGameAnimationStateData
{
    //this script is a state to grab the weapon with timing
    [CreateAssetMenu(fileName = "New Ability", menuName = "IndieGamePractice/Ability/ArmedDisArmedState")]
    public class ArmedDisArmedState : BaseStateData
    {
        [SerializeField] private float animationTiming;
        [SerializeField] private bool disarmWeapon;
        [SerializeField] private bool isWeaponEquiped;
        [SerializeField] private string bodyPartName;
        private bool isAnimatated;
        private PlayerVault playerVault;

        public override void OnEnterAnimation(Character character, AnimatorStateInfo stateInfo, Animator animator)
        {
            if (null == playerVault)
            {
                playerVault = GameManager._GetInstance._GetPlayerVault();
            }

            if (isWeaponEquiped && disarmWeapon)
            {
                isWeaponEquiped = false;
                disarmWeapon = false;
            }

            isAnimatated = false;
        }

        public override void OnUpdateAnimation(Character character, AnimatorStateInfo stateInfo, Animator animator)
        {
            if (stateInfo.normalizedTime >= animationTiming && !isAnimatated)
            {
                if (isWeaponEquiped)
                {
                    equipWeapon(character);
                }
                else if (disarmWeapon)
                {
                    disArmWeapon(character);
                }
                isAnimatated = true;
            }
        }

        public override void OnExitAnimation(Character character, AnimatorStateInfo stateInfo, Animator animator)
        {
            isAnimatated = false;
        }

        private void equipWeapon(Character character)
        {
            List<Collider> itemsDetects = character._VicinityDetector._VicinityDetects;
            int rand = Random.Range(0, itemsDetects.Count - 1);
            //to prevent type mismatch in the playervault scriptable object.
            //GameObject obj = itemsDetects[rand].GetComponent<WeaponMelee>()._WeaponMeleeData._WeaponObjectPrefab;
            GameObject obj = itemsDetects[rand].gameObject;
            GameManager._GetInstance._GetPlayerVault()._AddItems(obj);
            playerVault._SetAsChildPosition(obj);
        }

        private void disArmWeapon(Character character)
        {
            Transform bodyPartTransform = character._BodyPartTransform(bodyPartName); // get the parent transform
            GameObject obj = bodyPartTransform.GetChild(0).gameObject; //get the weapon from parent
            playerVault._SetAsChildPosition(obj);
            character._IsEquiped = false;
            character._CharacterRagdoll._SetupRagdollParts();
        }
    }
}
