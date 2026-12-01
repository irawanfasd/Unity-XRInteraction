using UnityEngine;
using System.IO;
using System;

public class S3DataLogger : MonoBehaviour
{
    [Header("Identitas Responden")]
    public string idPartisipan = "Siswa_01";
    
    private string jalurFileCSV;

    void Awake()
    {
        // Membuat nama file unik berdasarkan ID dan waktu mulai
        string waktuMulai = DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string namaFile = $"DataRiset_{idPartisipan}_{waktuMulai}.csv";
        
        // Menyimpan file di folder persistentDataPath (aman untuk PC & Headset VR)
        jalurFileCSV = Path.Combine(Application.persistentDataPath, namaFile);

        // Membuat header kolom CSV
        string header = "Timestamp,ID_Partisipan,Fase,Aksi,Durasi_Respon_Detik\n";
        File.WriteAllText(jalurFileCSV, header);

        Debug.Log("File CSV riset siap di: " + jalurFileCSV);
    }

    public void CatatAktivitas(string fase, string aksi, float durasiDetik)
    {
        string timestamp = DateTime.Now.ToString("HH:mm:ss.fff");
        // Menggunakan InvariantCulture agar desimal memakai titik (.) dan tidak merusak kolom CSV
        string durasiFormat = durasiDetik.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        
        string barisData = $"{timestamp},{idPartisipan},{fase},{aksi},{durasiFormat}\n";
        File.AppendAllText(jalurFileCSV, barisData);

        Debug.Log($"[CSV Tercatat] {fase} | {aksi} | {durasiFormat}s");
    }
}
