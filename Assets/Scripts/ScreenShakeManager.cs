using UnityEngine;

public class ScreenShakeManager : MonoBehaviour
{
    public static ScreenShakeManager Instance;
    private Vector3 originalPos;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            originalPos = transform.localPosition;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Shake(float duration, float strength)
    {
        StartCoroutine(DoShake(duration, strength));
    }

    private System.Collections.IEnumerator DoShake(float duration, float strength)
    {
        float t = 0;
        while (t < duration)
        {
            transform.localPosition = originalPos + Random.insideUnitSphere * strength;
            t += Time.deltaTime;
            yield return null;
        }
        transform.localPosition = originalPos;
    }
}
