using UnityEngine;

public class ExperienceGem : MonoBehaviour, ICollectible
{
    public int experienceAmount;

    public void Collect()
    {
        PlayerStats player = FindAnyObjectByType<PlayerStats>();
        player.IncreaseExperience(experienceAmount);
        Destroy(gameObject);
    }

    
}
