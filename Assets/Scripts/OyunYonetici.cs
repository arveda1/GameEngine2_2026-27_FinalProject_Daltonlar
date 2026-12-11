using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class OyunYonetici : MonoBehaviour
{
    public static OyunYonetici Ornek;

    public OyuncuKontrol oyuncu;
    public TextMeshProUGUI buzYazisi;
    public GameObject kazandinPaneli;

    public bool oyunBitti;

    private void Awake()
    {
        if (Ornek != null && Ornek != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Ornek = this;
        }
    }

    void Start()
    {
        kazandinPaneli.SetActive(false);
    }

    public void BuzYazisiniGuncelle(float buz)
    {
        buzYazisi.text = "Buz: %" + (int)buz;
    }

    public void Kazan()
    {
        oyunBitti = true;
        oyuncu.hareketEdebilir = false;
        kazandinPaneli.SetActive(true);
        Debug.Log("Bardağa ulaştın, kazandın!");
    }

    // Buz eriyince, suya değince veya Tekrar Oyna’ya basınca aynı sahneyi baştan yüklüyoruz.
    public void YenidenBaslat()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
