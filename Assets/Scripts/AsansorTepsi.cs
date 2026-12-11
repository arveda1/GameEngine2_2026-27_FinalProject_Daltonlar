using System.Collections;
using UnityEngine;

// Tepsi sahnedeki konumundan yukarı çıkar, sonra aynı yere döner. Hareket için dersteki MoveTo örneği kullanılıyor.
public class AsansorTepsi : MonoBehaviour
{
    public float yukseklik = 0.34f;

    void Start()
    {
        StartCoroutine(GidipGel());
    }

    IEnumerator GidipGel()
    {
        Vector3 alt = transform.position;
        Vector3 ust = alt + Vector3.up * yukseklik;
        while (true)
        {
            yield return StartCoroutine(MoveTo(ust));
            yield return new WaitForSeconds(1f);
            yield return StartCoroutine(MoveTo(alt));
            yield return new WaitForSeconds(1f);
        }
    }

    IEnumerator MoveTo(Vector3 target)
    {
        Vector3 start = transform.position;
        float elapsed = 0f;
        while (elapsed < 3f)
        {
            transform.position = Vector3.Lerp(start, target, elapsed / 3f);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = target;
    }
}
