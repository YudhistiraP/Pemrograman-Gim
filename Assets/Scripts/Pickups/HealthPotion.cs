using UnityEngine;

public class HealthPotion : Pickup, ICollectible
{
    public int healthRestore;
    public void Collect()
    {
        PlayerStats player = FindAnyObjectByType<PlayerStats>();
        player.RestoreHealth(healthRestore);
        
    }
}
