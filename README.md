
# Persuasive Flow Manager & S3 Data Logger

<p align="center">
  <b>Unity Interactive Simulation & Research Data Collection</b>
  <br>
  Sistem pengelolaan alur simulasi persuasive dan pencatatan aktivitas responden berbasis Unity.
</p>

<p align="center">
  <img src="https://img.shields.io/badge/Engine-Unity-black?logo=unity" />
  <img src="https://img.shields.io/badge/Language-C%23-239120?logo=csharp" />
  <img src="https://img.shields.io/badge/Data-CSV-217346?logo=microsoftexcel" />
  <img src="https://img.shields.io/badge/Platform-PC%20%7C%20VR-blue" />
  [Tonton Video Immersive Learning di YouTube](https://youtu.be/slte4sUwEIY)
  [![Immersive Learning: Belajar dan Berinteraksi dalam Dunia Virtual](https://youtube.com)](https://youtu.be/slte4sUwEIY)

</p>

---

## 📑 Daftar Isi

- [Overview](#-overview)
- [System Architecture](#-system-architecture)
- [Simulation Flow](#-simulation-flow)
- [Script Documentation](#-script-documentation)
- [Data Logging System](#-data-logging-system)
- [Unity Setup](#-unity-setup)
- [CSV Output](#-csv-output)
- [Technical Notes](#-technical-notes)

---

## 🎯 Overview

**Persuasive Flow Manager** merupakan sistem yang digunakan untuk mengatur alur simulasi pengambilan keputusan pengguna dalam lingkungan Unity.

Sistem ini terdiri dari dua script utama yang saling terintegrasi:

| Script | Tanggung Jawab |
|---|---|
| `PersuasiveFlowManager.cs` | Mengatur alur simulasi dan interaksi pengguna |
| `S3DataLogger.cs` | Merekam aktivitas dan menyimpan data responden |

Tujuan utama sistem ini adalah mengumpulkan data aktivitas pengguna selama simulasi, khususnya pilihan tindakan dan waktu yang dibutuhkan untuk mengambil keputusan.

### Key Features

- Pengaturan fase simulasi secara otomatis.
- Pilihan tindakan positif dan negatif.
- Integrasi animasi karakter menggunakan Animator.
- Perhitungan waktu respons pengguna.
- Pencatatan timestamp aktivitas.
- Penyimpanan data otomatis dalam format CSV.
- Mendukung penyimpanan melalui `Application.persistentDataPath`.

---

## 🏗 System Architecture

Kedua script memiliki tanggung jawab berbeda, tetapi saling terhubung melalui referensi `dataLogger`.

```mermaid
flowchart TD
    A([Start Simulation])
    B[PersuasiveFlowManager]
    C[Initialize Game Objects]
    D[Fase Hook]
    E[Show Action Choices]
    F{User Decision}
    G[Positive Action]
    H[Negative Action]
    I[Show Positive Consequence]
    J[Show Negative Consequence]
    K[Calculate Response Time]
    L[S3DataLogger]
    M[Save Activity to CSV]
    N[Show Reflection Button]
    
    A --> B
    B --> C
    C --> D
    D --> E
    E --> F
    F --> G
    F --> H
    G --> I
    H --> J
    I --> K
    J --> K
    K --> L
    L --> M
    M --> N
```

---

## 🔄 Simulation Flow

### 1. Fase Hook

Pengguna melihat skenario awal sebelum diberikan pilihan tindakan.

- Skenario ditampilkan selama 4 detik secara default.
- Aktivitas mulai menonton dicatat oleh Logger.
- Setelah durasi selesai, pilihan tindakan ditampilkan.

### 2. Fase Pilihan

Pengguna diberikan dua pilihan:

| Pilihan | Deskripsi |
|---|---|
| Positive Action | Melakukan tindakan membantu |
| Negative Action | Tidak melakukan tindakan membantu |

Ketika pilihan muncul, sistem mulai menghitung waktu respons menggunakan `Time.time`.

### 3. Fase Aksi

**Positive Action**

- Menyembunyikan tampilan skenario dan pilihan.
- Memicu animasi karakter melalui Trigger `Ditolong`.
- Menampilkan konsekuensi positif.
- Mencatat pilihan dan durasi respons.

**Negative Action**

- Menyembunyikan tampilan skenario dan pilihan.
- Menampilkan konsekuensi negatif.
- Mencatat pilihan dan durasi respons.

### 4. Fase Refleksi

Setelah pengguna menentukan pilihan:

- Sistem menunggu selama 4 detik.
- Tombol lanjut refleksi ditampilkan.
- Pengguna dapat melanjutkan ke tahapan refleksi melalui fungsi yang dihubungkan pada Button Unity.

---

## 💻 Script Documentation

<details>
<summary><b>1. PersuasiveFlowManager.cs</b></summary>

### Description

Script utama yang mengatur jalannya simulasi dan interaksi pengguna.

### Main Variables

| Variable | Description |
|---|---|
| `dataLogger` | Referensi ke S3DataLogger |
| `animatorTeman` | Mengontrol animasi karakter |
| `wadahHook` | Wadah skenario awal |
| `wadahPilihan` | Wadah pilihan tindakan |
| `konsekuensiPositif` | Tampilan konsekuensi positif |
| `konsekuensiNegatif` | Tampilan konsekuensi negatif |
| `tombolLanjutRefleksi` | Tombol menuju refleksi |
| `durasiHookDetik` | Durasi fase Hook |
| `waktuMulaiMemilih` | Waktu awal pengambilan keputusan |

### Main Methods

| Method | Function |
|---|---|
| `Start()` | Menginisialisasi kondisi awal simulasi |
| `MulaiFaseHook()` | Menjalankan fase Hook |
| `PilihAksiPositif()` | Memproses tindakan positif |
| `PilihAksiNegatif()` | Memproses tindakan negatif |
| `MunculkanTombolRefleksi()` | Menampilkan tombol refleksi |

### Response Time Calculation

Waktu respons dihitung menggunakan selisih waktu saat pengguna memilih dengan waktu ketika pilihan pertama kali ditampilkan.

```csharp
float durasiRagu = Time.time - waktuMulaiMemilih;
```

Contoh:

- Pilihan ditampilkan pada detik ke-10.
- Pengguna memilih pada detik ke-13.
- Waktu respons adalah 3 detik.

</details>

<details>
<summary><b>2. S3DataLogger.cs</b></summary>

### Description

Script yang bertugas mengumpulkan aktivitas responden dan menyimpannya ke dalam file CSV.

### Main Variables

| Variable | Description |
|---|---|
| `idPartisipan` | Identitas responden |
| `jalurFileCSV` | Lokasi penyimpanan file CSV |

### Main Methods

| Method | Function |
|---|---|
| `Awake()` | Membuat file CSV dan header |
| `CatatAktivitas()` | Mencatat aktivitas responden |

### Logging Process

1. Mengambil waktu pembuatan file.
2. Membuat nama file berdasarkan ID partisipan.
3. Menentukan lokasi penyimpanan.
4. Membuat header CSV.
5. Menerima data dari PersuasiveFlowManager.
6. Menambahkan aktivitas ke file CSV.

### Data Logging Function

```csharp
public void CatatAktivitas(
    string fase,
    string aksi,
    float durasiDetik
)
```

Parameter:

- `fase`: Tahapan simulasi.
- `aksi`: Aktivitas pengguna.
- `durasiDetik`: Waktu respons dalam detik.

</details>

---

## 📊 Data Logging System

Data aktivitas disimpan dalam format CSV (Comma-Separated Values).

### CSV Structure

| Column | Description |
|---|---|
| `Timestamp` | Waktu aktivitas dilakukan |
| `ID_Partisipan` | Identitas responden |
| `Fase` | Tahapan simulasi |
| `Aksi` | Aktivitas atau keputusan |
| `Durasi_Respon_Detik` | Durasi pengambilan keputusan |

### Example CSV Output

```csv
Timestamp,ID_Partisipan,Fase,Aksi,Durasi_Respon_Detik
13:15:00.000,Siswa_01,Fase_2_Hook,Mulai_Menonton_Skenario,0.00
13:15:07.250,Siswa_01,Fase_3_Aksi,Pilih_Positif,3.25
```

### File Naming Convention

Nama file dibuat berdasarkan ID partisipan dan waktu pembuatan.

```text
DataRiset_[ID_Partisipan]_[Timestamp].csv
```

Contoh:

```text
DataRiset_Siswa_01_20261201_131500.csv
```

### Storage Location

File disimpan menggunakan:

```csharp
Application.persistentDataPath
```

Lokasi penyimpanan menyesuaikan platform:

- **Windows:** Umumnya berada di `AppData/LocalLow`.
- **Android / VR:** Berada di direktori penyimpanan internal aplikasi.

Lokasi aktual dapat dilihat melalui Unity Console.

---

## ⚙ Unity Setup

### 1. Setup Data Logger

1. Buat GameObject kosong dengan nama `DataLogger`.
2. Tambahkan komponen `S3DataLogger`.
3. Isi `ID Partisipan` melalui Inspector.

### 2. Setup Flow Manager

1. Buat GameObject kosong dengan nama `PersuasiveFlowManager`.
2. Tambahkan komponen `PersuasiveFlowManager`.
3. Hubungkan referensi `DataLogger`.
4. Hubungkan Animator karakter teman.
5. Masukkan seluruh GameObject fase ke dalam Inspector.

### 3. Animator Configuration

Pastikan Animator Controller memiliki parameter Trigger:

```text
Ditolong
```

Trigger ini digunakan untuk menjalankan animasi karakter ketika pengguna memilih tindakan positif.

### 4. Button Configuration

Hubungkan fungsi melalui bagian `Button > OnClick()`.

| Button | Function |
|---|---|
| Positive Choice | `PilihAksiPositif()` |
| Negative Choice | `PilihAksiNegatif()` |
| Reflection | Fungsi perpindahan fase refleksi |

---

## 📝 Technical Notes

### Important Considerations

- Pastikan semua referensi GameObject telah dihubungkan melalui Inspector.
- Pastikan nama Trigger Animator sesuai dengan kode.
- Gunakan ID partisipan yang berbeda untuk setiap responden.
- Periksa lokasi file CSV melalui Unity Console.
- Pastikan perangkat memiliki izin penyimpanan yang diperlukan.
- Pertimbangkan pengamanan agar responden hanya dapat memilih satu tindakan.
- Simpan atau ekspor file CSV sebelum melakukan analisis data.

### Current Implementation Scope

Fitur yang sudah terdapat dalam kode:

- [x] Inisialisasi fase simulasi.
- [x] Tampilan skenario Hook.
- [x] Pilihan tindakan positif dan negatif.
- [x] Animasi karakter pada pilihan positif.
- [x] Tampilan konsekuensi.
- [x] Perhitungan waktu respons.
- [x] Pencatatan aktivitas ke CSV.
- [x] Tampilan tombol lanjut refleksi.

Fitur yang masih dapat dikembangkan:

- [ ] Pengamanan agar pilihan hanya dapat dilakukan sekali.
- [ ] Pencatatan jawaban refleksi.
- [ ] Pencatatan waktu penyelesaian simulasi.
- [ ] Sistem ekspor atau pengumpulan data dari perangkat VR.

---

## 📌 Conclusion

PersuasiveFlowManager dan S3DataLogger merupakan dua komponen utama yang bekerja secara terintegrasi dalam sistem simulasi.

`PersuasiveFlowManager` bertanggung jawab mengatur alur simulasi dan interaksi pengguna, sedangkan `S3DataLogger` bertugas mencatat aktivitas serta menyimpan data responden dalam format CSV.

Data yang dikumpulkan dapat digunakan untuk menganalisis pilihan tindakan dan waktu respons pengguna selama simulasi berlangsung.

---

<p align="center">
  <b>Persuasive Flow Simulation System</b>
  <br>
  <sub>Built with Unity & C#</sub>
</p>
