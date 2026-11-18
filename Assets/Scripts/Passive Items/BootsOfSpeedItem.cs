using System;
using UnityEngine;

public class BootsOfSpeedItem : PassiveItem
{
    protected override void ApplyMultiplier()
    {
        player.currentMovementSpeed *= 1 + passiveItemData.Multiplier / 100f;
    }
}
