using UnityEngine;

[CreateAssetMenu(fileName = "PowerUp", menuName = "Scriptable Objects/PowerUp")]
public class PowerUp : ScriptableObject
{
    [SerializeField] string powerType;
    [SerializeField] float valueChange;
    [SerializeField] float time;

    public string GetPowerType()
    {
        return powerType;
    }
    public float GetValueChange()
    {
        return valueChange;
    }

    public float GetTime()
    {
        return time;
    }
}
