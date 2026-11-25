
using UnityEngine;

public class MeleeWeaponBehaviour : MonoBehaviour
{
    public float destroyTime;
    public WeaponScriptableObject weaponData;

    protected float currentDamage;
    protected float currentCooldownDuration;
    protected float currentSpeed;
    protected int currentPierce;

    protected virtual void Awake()
    {
        currentDamage = weaponData.Damage;
        currentCooldownDuration = weaponData.CooldownDuration;
        currentSpeed = weaponData.Speed;
        currentPierce = weaponData.Pierce;
    }

    public float GetCurrentDamage()
    {
        return currentDamage *= FindAnyObjectByType<PlayerStats>().CurrentMight;
    }

    protected virtual void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            EnemyStats enemy = collision.GetComponent<EnemyStats>();

            if (enemy != null)
            {
                enemy.TakeDamage(GetCurrentDamage(),transform.position);
            }
        }
        else if (collision.CompareTag("Prop"))
        {
            if (collision.gameObject.TryGetComponent(out BreakableProps breakable))
            {
                breakable.TakeDamage(GetCurrentDamage());
                
            }
        }
    }
}
