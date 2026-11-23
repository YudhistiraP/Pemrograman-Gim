using UnityEngine;

public class ExperienceGem : Pickup
{
    public int experienceAmount;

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
        player.IncreaseExperience(experienceAmount);
        
    }

    

}
