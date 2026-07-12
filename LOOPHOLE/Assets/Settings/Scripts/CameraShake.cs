using UnityEngine;
using System.Collections;

public class CameraShake : MonoBehaviour
{
    private Vector3 originalPos;
    
    public void Shake(float duration, float magnitude)
    {
        originalPos = transform.localPosition;
        StartCoroutine(ShakeRoutine(duration, magnitude));
    }

    private IEnumerator ShakeRoutine(float duration, float magnitude)
    {
        float elapsed = 0.0f;
        while (elapsed < duration)
        {
          
            float currentMagnitude = magnitude * (1 - (elapsed / duration));

          
            Vector2 shakeOffset = Random.insideUnitCircle * currentMagnitude;

            transform.localPosition = new Vector3(originalPos.x + shakeOffset.x, originalPos.y + shakeOffset.y, originalPos.z);

            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPos;
    }
}