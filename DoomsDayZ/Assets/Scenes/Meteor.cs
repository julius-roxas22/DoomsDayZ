using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;

public class Meteor : MonoBehaviour
{
    [SerializeField] private List<Character> damageTakers = new List<Character>();
    [SerializeField] private float radius;

    // Update is called once per frame
    void Update()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, radius);

        List<Character> current = new List<Character>();
        foreach (Collider col in colliders)
        {
            Character c = col.GetComponent<Character>();

            if (null == c)
            {
                continue;
            }

            if (!current.Contains(c))
            {
                current.Add(c);
            }
        }

        foreach(Character c in current)
        {

        }
    }
}
