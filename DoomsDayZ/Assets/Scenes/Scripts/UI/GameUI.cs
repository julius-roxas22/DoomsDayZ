using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using IndieGameCharacterControllerSystem;
using IndieGameGameControllerSystem;
using IndieGameManagersSystem;
using IndieGameInventorySystem;

namespace IndieGameUISystem
{
    public class GameUI : MonoBehaviour
    {
        //basic draggable setup
        [Header("Bottom UI Container Setup")]
        public Slider _SliderScreenUIPlayerHealthBar;
        public Slider _SliderScreenUIPlayerStaminaBar;
        [SerializeField] private GameObject bottomTextContainerObject;
        [SerializeField] private GameObject menuPanelObject;

        //programmed in code setup
        [Space(17)]
        [Header("Game Setup (Programmable)")]
        public GameController _GameController;
        public List<CanvasContainerBase> _CanvasContainerList = new List<CanvasContainerBase>();

        private bool menuPanel;
        private RectTransform bottomUIContainerRectTransform;

        private void Awake()
        {
            bottomUIContainerRectTransform = bottomTextContainerObject.GetComponent<RectTransform>();
            if (null != menuPanelObject)
            {
                menuPanelObject.SetActive(false);
            }
        }

        private void Start()
        {
            if (null == _GameController)
            {
                _GameController = GameManager._GetInstance._GetGameController();
                setCharacterHealthBar();
                setCharacterStamina();
            }
        }

        //private void Update()
        //{
        //    //    if (VirtualInputManager.GetInstance._IsPressedESC)
        //    //    {
        //    //        menuPanel = !menuPanel;
        //    //        menuPanelObject.SetActive(menuPanel);
        //    //    }

        //    //    //check if the game is paused
        //    //    Time.timeScale = menuPanelObject.activeInHierarchy ? 0 : 1;
        //}

        public void _AddDicCanvasContainer(CanvasContainerBase container)
        {
            if (!_CanvasContainerList.Contains(container))
            {
                _CanvasContainerList.Add(container);
            }
        }

        public void _ShowBottomTextUI(Character character)
        {
            //GameObject obj = PoolObjectManager._GetInstance._GetPoolObject(1, _EPoolType.BottomTextUI);
            GameObject obj = UIElementPoolManager._GetInstance._GetPool(character, _EUIElementPoolType.BottomTextUI, 1);
            if (null != obj)
            {
                obj.transform.SetParent(bottomUIContainerRectTransform);
                obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            }
        }

        public void _CharacterCanvasDamageText(Character character, string damageText)
        {
            //GameObject obj = PoolObjectManager._GetInstance._GetPoolObject(character, _EPoolType.CharacterCanvasTextRootUI, 3);
            GameObject obj = UIElementPoolManager._GetInstance._GetPool(character, _EUIElementPoolType.CharacterCanvasTextRootUI, 3);
            if (null != obj)
            {
                obj.transform.SetParent(character._CharacterCanvasContainer.transform);
                obj.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
                character._CharacterCanvasContainer._DamageTakenText = obj.GetComponentInChildren<TMP_Text>();
                character._CharacterCanvasContainer._DamageTakenText.SetText(damageText);
            }
        }

        //public GameObject _GetDamageTextRootParent()
        //{
        //    return Instantiate(Resources.Load<GameObject>("DamageTextRootParent"));
        //}

        private void setCharacterHealthBar()
        {
            foreach (CanvasContainerBase container in _CanvasContainerList)
            {
                if (container._CanvasContainerType == _ECanvasContainerType.CharacterCanvas)
                {
                    CharacterCanvasContainer characterCanvasContainer = (CharacterCanvasContainer)container;

                    Character owner = characterCanvasContainer._CharacterOwner;
                    Slider healthBar = characterCanvasContainer._CharacterHealthBar;
                    Image visualDamageImg = characterCanvasContainer._VisualDamageIMG;

                    healthBar.maxValue = owner._HealthSystem._DefenseData._MaximumHealth;
                    healthBar.value = owner._HealthSystem._DefenseData._CurrentHealth;
                    visualDamageImg.fillAmount = owner._HealthSystem._DefenseData._CurrentHealth / owner._HealthSystem._DefenseData._MaximumHealth;
                }
            }
            _SliderScreenUIPlayerHealthBar.maxValue = _GameController._Character._HealthSystem._DefenseData._MaximumHealth;
            _SliderScreenUIPlayerHealthBar.value = _GameController._Character._HealthSystem._DefenseData._CurrentHealth;
        }

        private void setCharacterStamina()
        {
            _SliderScreenUIPlayerStaminaBar.maxValue = _GameController._Character._HealthSystem._DefenseData._MaximumStamina;
            _SliderScreenUIPlayerStaminaBar.value = _GameController._Character._HealthSystem._DefenseData._CurrentStamina;
        }

        public void _UpdatePlayerHealthBar(Character character)
        {
            CharacterCanvasContainer characterCanvasContainer = getCharacterCanvas(character);

            Slider healthBar = characterCanvasContainer._CharacterHealthBar;
            Image visualDamageImg = characterCanvasContainer._VisualDamageIMG;

            float currentHealth = character._HealthSystem._DefenseData._CurrentHealth;
            healthBar.value = Mathf.Lerp(healthBar.value, currentHealth, 8f * Time.deltaTime);
            float targetFill = currentHealth / character._HealthSystem._DefenseData._MaximumHealth;
            visualDamageImg.fillAmount = Mathf.Lerp(visualDamageImg.fillAmount, targetFill, 2f * Time.deltaTime);

            //UI healthbar of the player
            _SliderScreenUIPlayerHealthBar.value = _GameController._Character._HealthSystem._DefenseData._CurrentHealth;
        }

        private CharacterCanvasContainer getCharacterCanvas(Character character)
        {
            foreach (CanvasContainerBase canvasBase in _CanvasContainerList)
            {
                if (canvasBase._CanvasContainerType != _ECanvasContainerType.CharacterCanvas)
                {
                    continue;
                }

                CharacterCanvasContainer characterCanvasContainer = (CharacterCanvasContainer)canvasBase;

                if (character == characterCanvasContainer._CharacterOwner)
                {
                    return characterCanvasContainer;
                }
            }
            return null;
        }

        public void _UpdatePlayerStaminaBar()
        {
            _SliderScreenUIPlayerStaminaBar.value = _GameController._Character._HealthSystem._DefenseData._CurrentStamina;
        }

        //IEnumerator iEHealthBarIMGTransition(CharacterCanvasContainer characterContainer, float timeDelay)
        //{
        //    Character owner = characterContainer._CharacterOwner;
        //    Image hpIMG = characterContainer._HealthBarIMG;
        //    yield return new WaitForSeconds(timeDelay);
        //    float targetFill = owner._HealthSystem._CurrentHealth / owner._HealthSystem._MaximumHealth;
        //    while (!Mathf.Approximately(hpIMG.fillAmount, targetFill))
        //    {
        //        hpIMG.fillAmount = Mathf.MoveTowards(hpIMG.fillAmount, targetFill, 5f * Time.deltaTime);
        //        yield return null;
        //    }
        //}
    }
}