using UnityEngine;

public class Anvil : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        PlayerInventory p = collision.GetComponent<PlayerInventory>();
        if (p)
        {
            bool randomBool = Random.Range(0, 2) == 0;

            UseAnvil(p, randomBool);
            Destroy(gameObject);
        }
    }

    public void UseAnvil(PlayerInventory inventory, bool isHigherTier)
    {
        foreach (PlayerInventory.Slot s in inventory.weaponSlots)
        {
            Weapon w = s.item as Weapon;
            if (w.data.evolutionData == null) continue;

            foreach (ItemData.Evolution e in w.data.evolutionData)
            {
                if(e.condition == ItemData.Evolution.Condition.anvil)
                {
                    bool attempt = w.AttemptEvolution(e,0);
                    if (attempt) return;
                }
            }

        }
    }
}

    
