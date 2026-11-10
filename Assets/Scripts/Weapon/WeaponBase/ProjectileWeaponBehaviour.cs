using UnityEngine;

public class ProjectileWeaponBehaviour : MonoBehaviour
{
    protected Vector3 direction;
    public float destroyTime;

    protected virtual void Start()
    {
        Destroy(gameObject, destroyTime);
    }

    public void DirectionChecker(Vector3 dir)
    {
        direction = dir;

        float dirx = direction.x;
        float diry = direction.y;
        Vector3 scale = transform.localScale;
        Vector3 rotation = transform.rotation.eulerAngles;

        if (dirx < 0 && diry == 0)
        {

            scale.x = scale.x * -1;
            scale.y = scale.y * -1;
        }
        else if(dirx == 0 && diry < 0)
        {
            scale.y = scale.y * -1;
        }
        else if(dirx == 0 && diry > 0)
        {
            scale.x = scale.x * -1;
        }
        else if (dirx > 0 && diry > 0)
        {
            rotation.z = 0f;
        }
        else if (dirx > 0 && diry < 0)
        {
            rotation.z = -90f;
        }
        else if(dirx < 0 && diry > 0)
        {
            scale.x = scale.x * -1;
            scale.y = scale.y * -1;
            rotation.z = -90f;
        }
        else if (dirx < 0 && diry < 0)
        {
            scale.x = scale.x * -1;
            scale.y = scale.y * -1;
            rotation.z = 0f;
        }
        transform.localScale = scale;
        transform.rotation = Quaternion.Euler(rotation);
    }
}
