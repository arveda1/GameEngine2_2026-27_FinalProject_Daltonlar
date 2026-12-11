using System.Collections;
using UnityEngine;

// Beş damlayı birer saniye arayla bırakıyoruz. Son damladan 4 saniye sonra yeni seri başlıyor.
// Damla prefabının etiketi Su olmalı. BuzErime bu etiketi görünce sahneyi yeniden yükler.
public class SuDamlatici : MonoBehaviour
{
    public GameObject damla;

    Coroutine damlatma;

    void Start()
    {
        Baslat();
    }

    IEnumerator Damlat()
    {
        while (true)
        {
            for (int i = 0; i < 5; i++)
            {
                GameObject yeniDamla = Instantiate(damla, transform.position, Quaternion.identity);
                Destroy(yeniDamla, 3f);
                yield return new WaitForSeconds(1f);
            }
            yield return new WaitForSeconds(3f);
        }
    }

    public void Durdur()
    {
        StopCoroutine(damlatma);
    }

    public void Baslat()
    {
        damlatma = StartCoroutine(Damlat());
    }
}
