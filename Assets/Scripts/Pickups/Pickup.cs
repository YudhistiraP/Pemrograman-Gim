using UnityEngine;

public class Pickup : MonoBehaviour, ICollectible
{
    public bool isCollected = false;

    public virtual void Collect()
    {
        isCollected = true;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        if (collision.CompareTag("Player"))
        {
            
            Destroy(gameObject);
        }
    }
}
