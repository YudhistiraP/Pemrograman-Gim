using UnityEngine;

public class ImmolationController : WeaponController
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    protected override void Start()
    {
        base.Start();
    }

    // Update is called once per frame
    protected override void Attack()
    {
        base.Attack();
        GameObject spawnedImmolation = Instantiate(prefab);
        spawnedImmolation.transform.position = transform.position;
        spawnedImmolation.transform.parent = transform;
    }
}
