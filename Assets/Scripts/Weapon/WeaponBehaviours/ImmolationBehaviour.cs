
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ImmolationBehaviour : MeleeWeaponBehaviour
{
    private Dictionary<EnemyStats, HashSet<Collider2D>> markedEnemies =
        new Dictionary<EnemyStats, HashSet<Collider2D>>();

    private Dictionary<EnemyStats, Coroutine> damageCoroutines =
        new Dictionary<EnemyStats, Coroutine>();

    private Dictionary<BreakableProps, HashSet<Collider2D>> markedProps =
        new Dictionary<BreakableProps, HashSet<Collider2D>>();

    private Dictionary<BreakableProps, Coroutine> propCoroutines =
        new Dictionary<BreakableProps, Coroutine>();

    protected override void Start()
    {
        // Immolation tidak dihancurkan oleh destroyTime.
    }

    protected override void OnTriggerEnter2D(Collider2D col)
    {
        // Periksa Enemy
        EnemyStats enemy = col.GetComponentInParent<EnemyStats>();

        if (enemy != null)
        {
            if (!markedEnemies.ContainsKey(enemy))
                markedEnemies.Add(enemy, new HashSet<Collider2D>());

            markedEnemies[enemy].Add(col);

            if (!damageCoroutines.ContainsKey(enemy))
            {
                damageCoroutines.Add(
                    enemy,
                    StartCoroutine(DamageEnemy(enemy))
                );
            }

            return;
        }

        // Periksa Breakable Props
        BreakableProps prop = col.GetComponentInParent<BreakableProps>();

        if (prop != null)
        {
            if (!markedProps.ContainsKey(prop))
                markedProps.Add(prop, new HashSet<Collider2D>());

            markedProps[prop].Add(col);

            if (!propCoroutines.ContainsKey(prop))
            {
                propCoroutines.Add(
                    prop,
                    StartCoroutine(DamageProp(prop))
                );
            }
        }
    }

    private IEnumerator DamageEnemy(EnemyStats enemy)
    {
        WaitForSeconds wait =
            new WaitForSeconds(Mathf.Max(currentCooldownDuration, 0.01f));

        while (enemy != null && markedEnemies.ContainsKey(enemy))
        {
            enemy.TakeDamage(GetCurrentDamage(),transform.position);
            yield return wait;
        }

        damageCoroutines.Remove(enemy);
        markedEnemies.Remove(enemy);
    }

    private IEnumerator DamageProp(BreakableProps prop)
    {
        WaitForSeconds wait =
            new WaitForSeconds(Mathf.Max(currentCooldownDuration, 0.01f));

        while (prop != null && markedProps.ContainsKey(prop))
        {
            prop.TakeDamage(GetCurrentDamage());
            yield return wait;
        }

        propCoroutines.Remove(prop);
        markedProps.Remove(prop);
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        EnemyStats enemy = col.GetComponentInParent<EnemyStats>();

        if (enemy != null && markedEnemies.ContainsKey(enemy))
        {
            markedEnemies[enemy].Remove(col);

            if (markedEnemies[enemy].Count == 0)
            {
                if (damageCoroutines.TryGetValue(enemy, out Coroutine routine))
                    StopCoroutine(routine);

                damageCoroutines.Remove(enemy);
                markedEnemies.Remove(enemy);
            }

            return;
        }

        BreakableProps prop = col.GetComponentInParent<BreakableProps>();

        if (prop != null && markedProps.ContainsKey(prop))
        {
            markedProps[prop].Remove(col);

            if (markedProps[prop].Count == 0)
            {
                if (propCoroutines.TryGetValue(prop, out Coroutine routine))
                    StopCoroutine(routine);

                propCoroutines.Remove(prop);
                markedProps.Remove(prop);
            }
        }
    }

    private void OnDisable()
    {
        foreach (Coroutine routine in damageCoroutines.Values)
            if (routine != null) StopCoroutine(routine);

        foreach (Coroutine routine in propCoroutines.Values)
            if (routine != null) StopCoroutine(routine);

        damageCoroutines.Clear();
        propCoroutines.Clear();
        markedEnemies.Clear();
        markedProps.Clear();
    }
}
