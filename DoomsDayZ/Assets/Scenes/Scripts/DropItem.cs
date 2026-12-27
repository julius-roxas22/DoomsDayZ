using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameNpcSystem;

//data that is being dropped if npc dead
namespace IndieGameStandardData
{
    [CreateAssetMenu(fileName = "New DropItem Data", menuName = "IndieGamePractice/Standard/DropItemData")]
    public class DropItem : ScriptableObject
    {
        [Header("Setup Item and Level")]
        public _ENpcLevel _NpcLevel;
        public List<GameObject> _ItemSpawnList = new List<GameObject>();
    }
}