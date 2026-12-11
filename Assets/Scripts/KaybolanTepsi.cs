using System.Collections;
using UnityEngine;

// Buz tepsiye değince tepsi 1 saniye daha duruyor. Sonra 2 saniyeliğine görünüşü ve çarpışması kapanıyor.
public class KaybolanTepsi : MonoBehaviour
{
    bool calisiyor;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player") && !calisiyor)
        {
            StartCoroutine(Kaybol());
        }
    }

    IEnumerator Kaybol()
    {
        calisiyor = true;
        yield return new WaitForSeconds(1f);
        GetComponent<Renderer>().enabled = false;
        GetComponentInChildren<Collider>().enabled = false;
        yield return new WaitForSeconds(2f);
        GetComponent<Renderer>().enabled = true;
        GetComponentInChildren<Collider>().enabled = true;
        calisiyor = false;
    }
}
