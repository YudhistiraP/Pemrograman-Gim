using UnityEngine;

public class SeedOfMightItem : PassiveItem
{

    protected override void ApplyMultiplier()
    {
        player.CurrentMight *= 1 + passiveItemData.Multiplier / 100f;
    }
}
