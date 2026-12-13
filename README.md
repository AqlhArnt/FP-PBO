# 🌱 Eco Kids
### Aplikasi Edukasi Pengelolaan Sampah untuk Siswa Sekolah Dasar

Eco Kids adalah aplikasi desktop berbasis **C# Windows Forms (.NET 8)** yang dirancang sebagai media pembelajaran interaktif untuk membantu siswa **kelas 4 SD** memahami pengelolaan sampah dan pelestarian lingkungan melalui materi visual, permainan memilah sampah, dan umpan balik edukatif.

Aplikasi ini mengangkat topik pembelajaran **IPAS (Ilmu Pengetahuan Alam dan Sosial)** untuk SD Kelas 4, khususnya pengenalan sampah organik dan anorganik serta penerapan prinsip **3R (*Reduce, Reuse, Recycle*)** secara luring (*offline*) tanpa akun, server, jaringan, maupun iklan.

---

## 🔗 Tautan Penting

- **Repositori GitHub:** https://github.com/AqlhArnt/FP-PBO.git
- **Paket Rilis (Windows x64 Self-Contained):** https://github.com/AqlhArnt/FP-PBO/releases/tag/v1.0.0

---

## ✨ Ide, Pembeda, dan Tujuan Belajar

### Ide dan Pembeda
Banyak media belajar lingkungan untuk anak hanya berupa bacaan statis atau kuis hafalan tanpa konteks keseharian. **Eco Kids** dirancang berdasarkan hasil wawancara dengan calon pengguna (siswa SD) yang masih sering bingung membedakan jenis sampah sehari-hari dan cepat bosan jika hanya membaca buku teks.

Pembeda utama Eco Kids:
- Menggabungkan ringkasan materi terstruktur (**Eco Learning**) dengan latihan klasifikasi objek nyata secara bertahap (**Trash Sorting**) dalam 3 tingkat kesulitan (total 30 butir soal).
- Memberikan **umpan balik edukatif** pada setiap jawaban (baik benar maupun belum tepat) yang menjelaskan alasan kategori sampah dan cara pengelolaannya, bukan sekadar label "benar/salah".
- Menyimpan progres skor dan level tertinggi secara otomatis di perangkat lokal pengguna melalui antarmuka `IPenyimpanan` (`%AppData%\EcoKids\progres.json`) sehingga perkembangan belajar tetap tersimpan setelah aplikasi ditutup.

### Tujuan Belajar
Setelah menggunakan aplikasi Eco Kids, siswa diharapkan mampu:
1. Mengidentifikasi dan mengelompokkan contoh sampah sehari-hari ke dalam kategori **organik** dan **anorganik** dengan benar.
2. Memahami perbedaan karakteristik sampah organik dan anorganik serta contoh penerapan prinsip **3R (*Reduce, Reuse, Recycle*)** dalam kehidupan sehari-hari.
3. Menyelesaikan tantangan pemilahan sampah lintas level dengan memanfaatkan umpan balik edukatif pada setiap soal.

---

## 📚 Cakupan Materi dan Sumber Rujukan

### Cakupan Materi Pembelajaran
1. **Sampah Organik:** Pengertian sampah yang berasal dari makhluk hidup, sifat mudah terurai secara alami, contoh benda sehari-hari (daun kering, kulit pisang, sisa sayuran, cangkang telur, ampas kopi, sisa nasi, dll.), serta pemanfaatannya menjadi kompos.
2. **Sampah Anorganik:** Pengertian sampah yang sulit terurai secara alami (plastik, kaca, logam, karet), contoh benda sehari-hari (botol plastik, kaleng minuman, botol kaca, styrofoam, aluminium foil, pipa PVC, dll.), serta pentingnya pemilahan dan daur ulang.
3. **Prinsip 3R (*Reduce, Reuse, Recycle*):** Langkah nyata mengurangi timbulan sampah (*Reduce*), menggunakan kembali barang layak pakai (*Reuse*), dan mendaur ulang bahan bekas menjadi produk bermanfaat (*Recycle*).

### Sumber Rujukan Isi Pembelajaran
- Amalia Fitri, dkk. (2023). *Buku Ilmu Pengetahuan Alam dan Sosial untuk SD/MI Kelas IV (Edisi Revisi 2023)*. Jakarta: Pusat Perbukuan, Kementerian Pendidikan, Kebudayaan, Riset, dan Teknologi (khususnya materi tanggung jawab terhadap lingkungan, permasalahan lingkungan, dan upaya pelestarian bumi).
- Seluruh ikon/teks antarmuka menggunakan elemen bawaan Windows Forms dan karakter Unicode bebas lisensi tanpa mengambil aset berhak cipta pihak ketiga.

---

## 📌 Fitur Aplikasi

### 1. Dashboard (`DashboardForm`)
Halaman utama yang menjadi pusat navigasi aplikasi dengan ukuran teks minimal **14 pt** dan tata letak responsif untuk layar **1366 × 768** ke atas.

### 2. Eco Learning (`LearningForm`)
Menyediakan materi ringkas ramah anak mengenai sampah organik, sampah anorganik, dan prinsip 3R lengkap dengan contoh konkret dalam kehidupan sehari-hari.

### 3. Trash Sorting (`Form1` & `Logika`)
Permainan interaktif pemilahan sampah dengan rincian:
- **3 level kesulitan** (Level 1, Level 2, dan Level 3) dengan total **30 butir soal** sampah organik dan anorganik.
- **Sistem penilaian polimorfik** (`IPenilaian` → `PenilaianTrashSorting`) berdasarkan tingkat level.
- **Umpan balik edukatif** langsung setiap kali siswa memilih kategori sampah.
- **Pembaruan skor berbasis event** (`Permainan.SkorBerubah`) serta **penyimpanan progres lokal** dalam format JSON di `%AppData%\EcoKids\progres.json` melalui `IPenyimpanan` (`PenyimpananJson`).

### 4. Pengembangan Lanjutan (Ruang Lingkup Berikutnya)
- **Eco Transformation Challenge** dan **Eco Quiz & Points** disiapkan sebagai pengembangan tahap lanjut pada arsitektur kelas `Permainan` dan `IPenilaian`.

---

## 🏗️ Arsitektur & Penerapan Konsep PBO (K1–K7)

Solusi dibagi menjadi dua proyek terpisah agar logika domain murni terisolasi dari antarmuka pengguna:
- **`src/Logika`**: *Class library* C# yang berisi seluruh model domain, aturan permainan, penilaian, *exception*, *event*, dan penyimpanan lokal tanpa ketergantungan pada `System.Windows.Forms` (`K7`).
- **`src/Aplikasi`**: Aplikasi desktop Windows Forms (`net8.0-windows`) yang menangani tampilan dan interaksi pengguna.

Ringkasan pemenuhan rancangan OOP:
- **K1 (Enkapsulasi):** Field `private` dengan properti tervalidasi pada `Sampah`, `LevelPermainan`, dan `Permainan`, serta koleksi soal diekspos sebagai `IReadOnlyList<Sampah>`.
- **K2 (Komposisi & Pewarisan):** Hierarki `Sampah` → `SampahOrganik` dan `SampahAnorganik`, hierarki `Permainan` → `TrashSortingGame`, serta komposisi `Permainan` memiliki `LevelPermainan` dan `LevelPermainan` memiliki daftar `Sampah`.
- **K3 (Polimorfisme):** Override method abstrak `GetPenjelasanEdukasi()` dan `ToString()` pada turunan `Sampah`, serta `PeriksaJawaban()` pada `Permainan`.
- **K4 (Abstract Class, Interface, & DI):** Abstract class `Sampah` dan `Permainan`, interface `IPenilaian` (diimplementasikan oleh `PenilaianTrashSorting` dan `PenilaianEcoTransformation`) serta `IPenyimpanan` (`PenyimpananJson`) yang disuntikkan melalui konstruktor.
- **K5 (Exception & Life Cycle):** Custom exception `JawabanTidakValidException` dan `DataProgresException`, blok `try/catch/finally` bermakna pada operasi berkas dan jawaban, implementasi `IDisposable` pada `PenyimpananJson` yang dipanggil menggunakan `using`, serta konstruktor berantai `: this(...)` pada `Sampah`.
- **K6 (Event):** Event `SkorBerubah` pada kelas `Permainan` yang dilanggani (`+=`) oleh `Form1` untuk memperbarui tampilan informasi skor secara langsung.
- **K7 (Logika Murni):** Proyek `Logika` tidak merujuk pustaka UI maupun jaringan.

---

## 🚀 Cara Menjalankan dan Memakai Aplikasi

### Opsi A: Menjalankan dari Paket Rilis (Tanpa Visual Studio / .NET SDK)
Cara ini ditujukan bagi guru, siswa, atau penguji:
1. Buka halaman rilis di https://github.com/AqlhArnt/FP-PBO/releases/tag/v1.0.0.
2. Unduh berkas **`EcoKids-win-x64.zip`** dari bagian *Assets*.
3. Ekstrak berkas `.zip` tersebut ke folder mana saja di komputer Windows (64-bit).
4. Buka folder hasil ekstrak dan jalankan **`Aplikasi.exe`**.

### Opsi B: Menjalankan dari Kode Sumber (Untuk Pengembang)
Prasyarat: Windows OS dan **.NET 8 SDK**.
```bash
git clone [https://github.com/AqlhArnt/FP-PBO.git](https://github.com/AqlhArnt/FP-PBO.git)
cd FP-PBO
dotnet build EcoKids.slnx
dotnet run --project src/Aplikasi
```

## Panduan Singkat Cara Memakai Aplikasi
Setelah aplikasi terbuka di layar Dashboard, pilih kartu ECO LEARNING untuk membaca ringkasan materi sampah organik, anorganik, dan prinsip 3R terlebih dahulu.

Klik Kembali ke Dashboard, lalu pilih kartu TRASH SORTING untuk memulai permainan.

Baca nama benda sampah yang muncul pada soal, lalu klik tombol Sampah Organik atau Sampah Anorganik.

Perhatikan umpan balik edukatif di bawah tombol untuk memahami alasan pengelompokan sampah tersebut.

Selesaikan 10 soal pada setiap level untuk membuka level berikutnya (hingga Level 3 / total 30 soal). Skor dan level tertinggi yang diselesaikan akan tersimpan otomatis di komputer.


## 📂 Struktur Project

```text
FP-PBO/
├── src/
│   ├── Aplikasi/
│   │   ├── Aplikasi.csproj
│   │   ├── Program.cs
│   │   ├── DashboardForm.cs
│   │   ├── LearningForm.cs
│   │   ├── Form1.cs
│   │   └── Form1.Designer.cs
│   └── Logika/
│       ├── Logika.csproj
│       ├── IPenilaian.cs
│       ├── Sampah.cs
│       ├── Permainan.cs
│       └── PenyimpananProgres.cs
├── EcoKids.slnx
├── README.md
├── AI-LOG.md
└── .gitignore
```


## 👥 Tim Pengembang (Kelompok 16)

| Nama | NRP | Akun GitHub | Tanggung Jawab |
|---|---|---|---|
| Joel Angga Fransmartua Manalu | 5025251212 | `joelangga` | Dashboard, navigasi antarform, tampilan Eco Learning, serta integrasi antarmuka |
| Muhammad Aqilah Arianto | 5025251203 | `AqlhArnt` | Logika domain permainan (`Sampah`, `Permainan`, `IPenilaian`), event/exception, penyimpanan progres lokal, dan paket rilis |
| Semua | - | - | Perancangan soal/kuis, pengelolaan hasil pembelajaran, serta pengujian aplikasi |

---

## 📄 Lisensi

Project ini dikembangkan untuk memenuhi kebutuhan **Proyek Akhir mata kuliah Pemrograman Berorientasi Objek (PBO)** Semester Gasal 2026/2027.