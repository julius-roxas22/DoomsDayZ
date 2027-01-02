using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameManagersSystem;
using TMPro;
using UnityEngine.UI;
using IndieGameCharacterControllerSystem;

namespace IndieGameUISystem
{
    public class CharacterCanvasContainer : CanvasContainerBase
    {
        // assign data programmatically
        [HideInInspector] public Character _CharacterOwner;
        [HideInInspector] public TMP_Text _DamageTakenText;

        [Header("Manually Setup")]
        public Image _VisualDamageIMG; // attached image manually
        public Slider _CharacterHealthBar; // attached slider manually
        public float healthBarIMGTransitionSpeed = 15f;

        public GameObject _HealthBar;
        protected override void Awake()
        {
            base.Awake();
            _CharacterOwner = GetComponentInParent<Character>();
        }

        protected override void Update()
        {
            base.Update();
            if (null != _HealthBar)
            {
                Vector3 pos = _CharacterOwner.transform.position + Vector3.up * 2f;
                _HealthBar.transform.SetPositionAndRotation(pos, Quaternion.identity);
                //_HealthBar.transform.LookAt(CameraManager._GetInstance._Cam.transform);
            }
        }
    }
}

