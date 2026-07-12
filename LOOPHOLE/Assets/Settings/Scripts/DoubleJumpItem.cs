using UnityEngine;

public class DoubleJumpItem : MonoBehaviour, IItem
{
    public void ApplyEffect(Chapter4Player player)
    {
        player.GetDoubleJump(); 
    }
}