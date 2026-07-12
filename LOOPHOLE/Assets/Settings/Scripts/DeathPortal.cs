using UnityEngine;

public class DeathPortal : MonoBehaviour
{
    [Header("크기 랜덤 범위 세팅")]
    public float minScale = 2.5f;
    public float maxScale = 3.5f;

    void Start()
    {
 
        float randomScale = Random.Range(minScale, maxScale);

    
        transform.localScale = new Vector3(randomScale, randomScale, 1f);
    }
}