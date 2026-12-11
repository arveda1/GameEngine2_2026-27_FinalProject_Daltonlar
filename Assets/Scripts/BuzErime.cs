using UnityEngine;

public class BuzErime : MonoBehaviour
{
    public float buz = 100f;          // %100, buz modelinin sahnedeki ilk boyutu.
    public float normalErime = 2.5f;
    public float sicakErime = 12f;    // Normal erimeye eklenen miktar.
    public float sogukDonma = 25f;

    public Transform buzModeli;            // Inspector’da boyutu değişecek alt objeyi bağla.
    public ParticleSystem erimeEfekti;
    public ParticleSystem donmaEfekti;

    private bool sicakta;
    private bool sogukta;
    private Vector3 ilkBoyut;

    void Start()
    {
        ilkBoyut = buzModeli.localScale;
    }

    void Update()
    {
        if (OyunYonetici.Ornek.oyunBitti)
        {
            return;
        }

        // Normal erime soğukta da devam ediyor. Soğuk alan eriyenden daha fazlasını geri veriyor.
        buz -= normalErime * Time.deltaTime;

        if (sicakta)
        {
            buz -= sicakErime * Time.deltaTime;
        }
        if (sogukta)
        {
            buz += sogukDonma * Time.deltaTime;
        }

        if (buz > 100f)
        {
            buz = 100f;
        }

        if (buz <= 0f)
        {
            Debug.Log("Buz eridi!");
            OyunYonetici.Ornek.YenidenBaslat();
            return;
        }

        // Model eridikçe küçülüyor. %30 alt sınır, sıfıra gelince sahne zaten yeniden yükleniyor.
        float boyut = 0.3f + 0.7f * (buz / 100f);
        buzModeli.localScale = ilkBoyut * boyut;
        OyunYonetici.Ornek.BuzYazisiniGuncelle(buz);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Sicak"))
        {
            sicakta = true;
            erimeEfekti.Play();
        }

        if (other.CompareTag("Soguk"))
        {
            sogukta = true;
            donmaEfekti.Play();
        }

        if (other.CompareTag("Hedef"))
        {
            OyunYonetici.Ornek.Kazan();
        }

        // Su damlaları da Su etiketiyle buraya düşüyor.
        if (other.CompareTag("Su"))
        {
            Debug.Log("Suya düştün!");
            OyunYonetici.Ornek.YenidenBaslat();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Sicak"))
        {
            sicakta = false;
            erimeEfekti.Stop();
        }

        if (other.CompareTag("Soguk"))
        {
            sogukta = false;
            donmaEfekti.Stop();
        }
    }
}
