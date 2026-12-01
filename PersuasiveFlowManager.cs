using UnityEngine;
using System.Collections;

public class PersuasiveFlowManager : MonoBehaviour
{
    [Header("Referensi Logger & Karakter")]
    public S3DataLogger dataLogger;
    public Animator animatorTeman;

    [Header("Wadah Objek Fase")]
    public GameObject wadahHook;
    public GameObject wadahPilihan;
    public GameObject konsekuensiPositif;
    public GameObject konsekuensiNegatif;
    public GameObject tombolLanjutRefleksi;

    [Header("Pengaturan Waktu")]
    public float durasiHookDetik = 4f; 

    private float waktuMulaiMemilih;

    void Start()
    {
        if (wadahHook != null) wadahHook.SetActive(true);
        if (wadahPilihan != null) wadahPilihan.SetActive(false);
        if (konsekuensiPositif != null) konsekuensiPositif.SetActive(false);
        if (konsekuensiNegatif != null) konsekuensiNegatif.SetActive(false);
        if (tombolLanjutRefleksi != null) tombolLanjutRefleksi.SetActive(false);

        StartCoroutine(MulaiFaseHook());
    }

    IEnumerator MulaiFaseHook()
    {
        if (dataLogger != null)
            dataLogger.CatatAktivitas("Fase_2_Hook", "Mulai_Menonton_Skenario", 0f);

        yield return new WaitForSeconds(durasiHookDetik);

        if (wadahPilihan != null) wadahPilihan.SetActive(true);
        waktuMulaiMemilih = Time.time;
    }

    public void PilihAksiPositif()
    {
        float durasiRagu = Time.time - waktuMulaiMemilih;
        if (wadahPilihan != null) wadahPilihan.SetActive(false);
        if (wadahHook != null) wadahHook.SetActive(false);

        // Picu animasi karakter berdiri
        if (animatorTeman != null)
            animatorTeman.SetTrigger("Ditolong");

        if (konsekuensiPositif != null) konsekuensiPositif.SetActive(true);

        if (dataLogger != null)
            dataLogger.CatatAktivitas("Fase_3_Aksi", "Pilih_Positif", durasiRagu);

        StartCoroutine(MunculkanTombolRefleksi());
    }

    public void PilihAksiNegatif()
    {
        float durasiRagu = Time.time - waktuMulaiMemilih;
        if (wadahPilihan != null) wadahPilihan.SetActive(false);
        if (wadahHook != null) wadahHook.SetActive(false);

        if (konsekuensiNegatif != null) konsekuensiNegatif.SetActive(true);

        if (dataLogger != null)
            dataLogger.CatatAktivitas("Fase_3_Aksi", "Pilih_Negatif", durasiRagu);

        StartCoroutine(MunculkanTombolRefleksi());
    }

    IEnumerator MunculkanTombolRefleksi()
    {
        yield return new WaitForSeconds(4f);
        if (tombolLanjutRefleksi != null)
            tombolLanjutRefleksi.SetActive(true);
    }
}
