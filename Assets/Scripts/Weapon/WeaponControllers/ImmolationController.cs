
using UnityEngine;

public class ImmolationController : WeaponController
{
    private GameObject spawnedImmolation;

    protected override void Start()
    {
        base.Start();
    }

    protected override void Attack()
    {
        
        if (spawnedImmolation != null)
            return;

        base.Attack();

        spawnedImmolation = Instantiate(
            weaponData.Prefab,
            transform.position,
            Quaternion.identity
        );

        spawnedImmolation.transform.SetParent(transform, true);

    }
}
