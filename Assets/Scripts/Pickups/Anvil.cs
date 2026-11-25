using UnityEngine;

public class Anvil : MonoBehaviour
{
    InventoryManager inventory;

    void Start()
    {
        inventory = FindAnyObjectByType<InventoryManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            UseAnvil();
            Destroy(gameObject);
        }
    }

    public void UseAnvil()
    {
        if(inventory.GetPossibleEvolutions().Count <= 0)
        {
            Debug.Log("No evolution");
            return;
        }
        WeaponEvolutionBlueprint toEvolve = inventory.GetPossibleEvolutions()[Random.Range(0, inventory.GetPossibleEvolutions().Count)];
        inventory.EvolveWeapon(toEvolve);
    }
}

    
