using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [Header("Weapon Stats")]
    public GameObject prefab;
    public float damage;
    public float speed;
    public float cooldownDuration;
    float currentCooldown;
    public int pierce;
    protected PlayerMovement pm;

    virtual protected void Start()
    {
        pm = FindAnyObjectByType<PlayerMovement>();
        currentCooldown = cooldownDuration;
    }

    // Update is called once per frame
    virtual protected void Update()
    {
        currentCooldown -= Time.deltaTime;
        if(currentCooldown <= 0f)
        {
            Attack();
        }

    }

    virtual protected void Attack()
    {
        currentCooldown = cooldownDuration;

    }
}
