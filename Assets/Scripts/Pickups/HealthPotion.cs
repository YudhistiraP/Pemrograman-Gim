using UnityEngine;

public class HealthPotion : Pickup
{
    public int healthRestore;
    public override void Collect()
    {
        if (isCollected)
        {
            return;
        }
        else
        {
            base.Collect();
        }

        PlayerStats player = FindAnyObjectByType<PlayerStats>();
        player.RestoreHealth(healthRestore);
        
    }
}
