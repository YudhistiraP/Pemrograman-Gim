using UnityEngine;

[CreateAssetMenu (fileName = "WeaponEvolutionBlueprint", menuName ="Scriptable Objects/WeaponEvolutionBlueprint")]
public class WeaponEvolutionBlueprint : ScriptableObject
{
    public WeaponScriptableObject baseWeaponData;
    public PassiveItemScriptableObject catalystItemData;
    public WeaponScriptableObject evolvedWeaponData;
    public GameObject evolvedWeapon;

    void Start()
    {
        
    }

    
    void Update()
    {
        
    }
}
