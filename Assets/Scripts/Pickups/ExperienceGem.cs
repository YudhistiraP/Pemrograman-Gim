using UnityEngine;

public class ExperienceGem : Pickup, ICollectible
{
    public int experienceAmount;

    public void Collect()
    {
        
        PlayerStats player = FindAnyObjectByType<PlayerStats>();
        player.IncreaseExperience(experienceAmount);
        
    }

    

}
