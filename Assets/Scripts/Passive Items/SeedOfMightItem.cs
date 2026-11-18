using UnityEngine;

public class SeedOfMightItem : PassiveItem
{

    protected override void ApplyMultiplier()
    {
        player.currentMight *= 1 + passiveItemData.Multiplier / 100f;
    }
}
