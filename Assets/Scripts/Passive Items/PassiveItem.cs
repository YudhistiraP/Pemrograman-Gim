using UnityEngine;

public class PassiveItem : MonoBehaviour
{
    protected PlayerStats player;
    public PassiveItemScriptableObject passiveItemData;

    protected virtual void ApplyMultiplier()
    {

    }

    void Start()
    {
        player = FindAnyObjectByType<PlayerStats>();
        ApplyMultiplier();
    }

    
    
}
