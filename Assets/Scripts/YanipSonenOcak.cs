using System.Collections;
using UnityEngine;

// Ocak iki saniyede bir durum değiştiriyor.
public class YanipSonenOcak : MonoBehaviour
{
    public Transform sicakAlan;
    public GameObject ates;

    void Start()
    {
        StartCoroutine(YanSon());
    }

    IEnumerator YanSon()
    {
        while (true)
        {
            yield return new WaitForSeconds(2f);
            ates.SetActive(false);
            sicakAlan.position += Vector3.down * 100f; // Ocak sönünce sıcak alanı aşağı taşıyoruz ki buzun tetikleyiciden çıkışı algılansın.
            yield return new WaitForSeconds(2f);
            ates.SetActive(true);
            sicakAlan.position += Vector3.up * 100f;
        }
    }
}
