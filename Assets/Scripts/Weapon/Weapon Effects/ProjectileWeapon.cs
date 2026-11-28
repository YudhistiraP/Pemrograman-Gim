
using UnityEngine;

public class ProjectileWeapon : Weapon
{
    protected float currentAttackInterval;
    protected int currentAttackCount;

    protected override void Update()
    {
        // Cooldown utama tetap berjalan.
        currentCooldown -= Time.deltaTime;

        // Jika masih ada projectile dalam satu rangkaian serangan.
        if (currentAttackCount > 0)
        {
            currentAttackInterval -= Time.deltaTime;

            if (currentAttackInterval <= 0)
            {
                Attack(currentAttackCount);
            }

            return;
        }

        // Mulai serangan baru jika cooldown selesai.
        if (currentCooldown <= 0)
        {
            Attack(currentStats.number);
        }
    }

    public override bool CanAttack()
    {
        if (currentAttackCount > 0)
            return true;

        return base.CanAttack();
    }

    protected override bool Attack(int attackCount = 1)
    {
        if (!currentStats.projectilePrefab)
        {
            Debug.LogWarning(
                $"Projectile prefab has not been assigned for {name}"
            );

            currentCooldown = currentStats.cooldown;
            return false;
        }

        // Periksa apakah ini tembakan pertama atau tembakan lanjutan.
        bool isFollowUpShot = currentAttackCount > 0;

        // Tembakan pertama harus menggunakan cooldown utama.
        // Tembakan lanjutan tidak perlu mengatur ulang cooldown.
        if (!isFollowUpShot)
        {
            if (!base.Attack(attackCount))
                return false;
        }

        float spawnAngle = GetSpawnAngle();

        Projectile prefab = Instantiate(
            currentStats.projectilePrefab,
            owner.transform.position + (Vector3)GetSpawnOffset(spawnAngle),
            Quaternion.Euler(0, 0, spawnAngle)
        );

        prefab.weapon = this;
        prefab.owner = owner;

        // Atur jumlah projectile yang masih harus ditembakkan.
        currentAttackCount = Mathf.Max(0, attackCount - 1);

        if (currentAttackCount > 0)
        {
            currentAttackInterval = currentStats.projectileInterval;
        }

        return true;
    }

    protected virtual float GetSpawnAngle()
    {
        return Mathf.Atan2(
            movement.lastMovedVector.y,
            movement.lastMovedVector.x
        ) * Mathf.Rad2Deg;
    }

    protected virtual Vector2 GetSpawnOffset(float spawnAngle = 0)
    {
        return Quaternion.Euler(0, 0, spawnAngle) * new Vector2(
            Random.Range(
                currentStats.spawnVariance.xMin,
                currentStats.spawnVariance.xMax
            ),
            Random.Range(
                currentStats.spawnVariance.yMin,
                currentStats.spawnVariance.yMax
            )
        );
    }
}
