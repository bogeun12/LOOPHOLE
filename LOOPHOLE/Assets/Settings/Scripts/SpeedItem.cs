using UnityEngine;

public class SpeedItem : MonoBehaviour, IItem
{
    public float duration = 3f;

    public void ApplyEffect(Chapter4Player player)
    {
        player.GetSpeedUp(duration); 
    }
}