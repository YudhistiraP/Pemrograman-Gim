using UnityEngine;

public class MeleeWeaponBehaviour : MonoBehaviour
{
    public float destroyTime;

    protected virtual void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
