using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using IndieGameCharacterControllerSystem;

public class Meteor : MonoBehaviour
{
    [SerializeField] private List<Character> damageTakers = new List<Character>();
    [SerializeField] private float radius;

    // Update is called once per frame
    [SerializeField] private float fireRateDelay;
    private float delay = 0;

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

        foreach (Character c in current)
        {
            if (!damageTakers.Contains(c))
            {
                damageTakers.Add(c);
            }
        }


        if (damageTakers.Count > 0)
        {
            delay += Time.deltaTime;
            if (delay >= fireRateDelay)
            {
                takeDamage();
                delay = 0f;
            }
        }

        damageTakers.RemoveAll(e => !current.Contains(e));

    }

    private void takeDamage()
    {
        foreach (Character c in damageTakers)
        {
            c._DamageDetector._TakeDamage(0.4f);
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, radius);
    }
}
