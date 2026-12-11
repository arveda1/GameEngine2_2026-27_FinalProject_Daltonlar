using UnityEngine;
using UnityEngine.InputSystem;

// A/D ile dönüyoruz, W/S ile baktığımız yönde ileri geri kuvvet veriyoruz.
// Yön değişse de eski hız hemen silinmiyor, o yüzden buz bir süre kayıyor.
public class OyuncuKontrol : MonoBehaviour
{
    PlayerInput girdi;
    Rigidbody govde;
    InputAction yurume;
    InputAction ziplama;

    private Vector2 yon;

    public float hiz = 4f;         // Yatay hız sınırı.
    public float kuvvet = 4f;
    public float surtunme = 2f;    // Bunu düşürürsek buz daha uzun kayar.
    public float donmeHizi = 120f; // Saniyedeki dönüş açısı.
    public float ziplamaGucu = 6f;

    public bool hareketEdebilir = true; // Bardağa ulaşınca OyunYonetici kontrolleri kapatıyor.

    private void Awake()
    {
        govde = GetComponent<Rigidbody>();
        girdi = GetComponent<PlayerInput>();
        ziplama = girdi.actions.FindAction("jump");
        yurume = girdi.actions.FindAction("move");
    }

    void Start()
    {
        ziplama.started += Zipla;
    }

    private void OnDestroy()
    {
        // Sahne yenilenirken eski oyuncunun zıplama bağlantısını kaldırıyoruz.
        ziplama.started -= Zipla;
    }

    private void Zipla(InputAction.CallbackContext baglam)
    {
        // Ders örneğindeki gibi dikey hıza bakıyoruz. Hız sıfıra yakınsa zıplamaya izin veriyoruz.
        if (hareketEdebilir && Mathf.Abs(govde.linearVelocity.y) < 0.1f)
        {
            govde.linearVelocity = new Vector3(govde.linearVelocity.x, ziplamaGucu, govde.linearVelocity.z);
        }
    }

    void Update()
    {
        yon = yurume.ReadValue<Vector2>();

        if (!hareketEdebilir)
        {
            yon = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        float donus = yon.x * donmeHizi * Time.fixedDeltaTime;
        govde.MoveRotation(govde.rotation * Quaternion.Euler(0f, donus, 0f));

        govde.AddForce(transform.forward * yon.y * kuvvet);

        // Sürtünme ve hız sınırı yatayda. Aşağıda dikey hızı geri koyuyoruz ki zıplama etkilenmesin.
        Vector3 duzHiz = new Vector3(govde.linearVelocity.x, 0f, govde.linearVelocity.z);

        duzHiz = Vector3.MoveTowards(duzHiz, Vector3.zero, surtunme * Time.fixedDeltaTime);

        if (duzHiz.magnitude > hiz)
        {
            duzHiz = duzHiz.normalized * hiz;
        }

        govde.linearVelocity = new Vector3(duzHiz.x, govde.linearVelocity.y, duzHiz.z);
    }
}
