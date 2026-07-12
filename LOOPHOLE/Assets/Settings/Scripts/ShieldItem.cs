using UnityEngine;

public class ShieldItem : MonoBehaviour, IItem
{
    public float duration = 3f;

    public void ApplyEffect(Chapter4Player player)
    {
        player.GetShield(duration); 
    }
}