using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//HACK:: temporary data container
namespace IndieGameInventorySystem
{
    [CreateAssetMenu(fileName = "New Player Vault Data Container", menuName = "IndieGamePractice/PlayerVaultData/ItemHandler")]
    public class PlayerVaultData : ScriptableObject
    {
        public List<GameObject> _Items = new List<GameObject>();
    }
}

