# 🌱 Eco Kids
### Aplikasi Edukasi Pengelolaan Sampah untuk Siswa Sekolah Dasar

Eco Kids adalah aplikasi desktop berbasis **C# Windows Forms** yang dirancang sebagai media pembelajaran interaktif untuk membantu siswa kelas 4 SD memahami pengelolaan sampah melalui materi edukasi dan permainan sederhana.

Aplikasi ini mengangkat topik pembelajaran IPAS, khususnya pengelolaan sampah organik, sampah anorganik, serta penerapan prinsip 3R (*Reduce, Reuse, Recycle*).

---

## 📌 Fitur Aplikasi

### 1. Dashboard
Halaman utama yang menjadi pusat navigasi untuk mengakses berbagai fitur pembelajaran Eco Kids.

### 2. Eco Learning
Menyediakan materi edukasi mengenai:
- Sampah organik.
- Sampah anorganik.
- Prinsip 3R (Reduce, Reuse, Recycle).

### 3. Trash Sorting
Permainan interaktif untuk melatih pengguna mengidentifikasi dan memilah jenis sampah.

Fitur yang tersedia:
- 3 level permainan.
- Total 30 soal.
- Sistem penilaian dan perhitungan skor.
- Feedback edukatif berdasarkan jawaban pengguna.

### 4. Eco Transformation Challenge
Direncanakan sebagai fitur tantangan edukatif untuk mengenalkan pemanfaatan kembali dan pengolahan sampah menjadi sesuatu yang lebih berguna.

### 5. Eco Quiz
Direncanakan sebagai fitur kuis untuk mengukur pemahaman pengguna terhadap materi pengelolaan sampah.

> **Catatan:** Eco Transformation Challenge dan Eco Quiz masih dalam tahap pengembangan dan integrasi.

---

## 🛠️ Teknologi yang Digunakan

| Teknologi | Kegunaan |
|---|---|
| C# | Bahasa pemrograman utama |
| .NET 8 | Framework aplikasi |
| Windows Forms | Pengembangan antarmuka desktop |
| Visual Studio / VS Code | Lingkungan pengembangan |
| Git & GitHub | Version control dan kolaborasi |

---

## 📂 Struktur Project

```text
FP-PBO/
│
├── src/
│   ├── Aplikasi/
│   │   ├── Aplikasi.csproj
│   │   ├── Program.cs
│   │   ├── Form1.cs
│   │   ├── Form1.Designer.cs
│   │   ├── DashboardForm.cs
│   │   └── LearningForm.cs
│   │
│   └── Logika/
│       ├── Logika.csproj
│       ├── IPenilaian.cs
│       ├── Permainan.cs
│       └── Sampah.cs
│
├── EcoKids.slnx
├── README.md
├── AI-LOG.md
└── .gitignore
```

---

## ⚙️ Persyaratan Sistem

Sebelum menjalankan aplikasi, pastikan perangkat telah memiliki:

- Windows OS.
- .NET 8 SDK.
- Terminal atau command prompt.
- Git (opsional, jika melakukan clone repository).

---

## 🚀 Cara Menjalankan Aplikasi

**1. Clone repository**

```bash
git clone https://github.com/AqlhArnt/FP-PBO.git
```

**2. Masuk ke folder project**

```bash
cd FP-PBO
```

**3. Build aplikasi**

```bash
dotnet build EcoKids.slnx
```

**4. Jalankan aplikasi**

```bash
dotnet run --project src/Aplikasi/Aplikasi.csproj
```

---

## 👥 Tim Pengembang

| Nama | Tanggung Jawab |
|---|---|
| Joel Angga Fransmartua Manalu | Dashboard, Navigation, Eco Learning, dan integrasi antarmuka |
| Muhammad Aqilah | Trash Sorting dan Eco Transformation Challenge |
| Semua | Eco Quiz, hasil pembelajaran, dan penyimpanan progres |

---

## 🎯 Tujuan Pengembangan

Eco Kids dikembangkan untuk:
1. Meningkatkan pemahaman siswa mengenai jenis-jenis sampah.
2. Mengenalkan kebiasaan memilah sampah sejak dini.
3. Memperkenalkan penerapan prinsip 3R dalam kehidupan sehari-hari.
4. Menghadirkan pengalaman belajar yang interaktif melalui permainan edukatif.

---

## 📈 Development Progress

| Komponen | Status |
|---|---|
| Dashboard | Selesai |
| Navigation | Selesai |
| Eco Learning | Selesai |
| Trash Sorting | Selesai |
| Eco Transformation Challenge | Dalam pengembangan |
| Eco Quiz | Dalam pengembangan |
| Integrasi keseluruhan aplikasi | Dalam pengembangan |

---

## 📄 Lisensi

Project ini dikembangkan untuk memenuhi kebutuhan **Final Project mata kuliah Pemrograman Berorientasi Objek (PBO)**.

---

<p align="center">
  🌍 <b>Learn Today, Save Tomorrow!</b> 🌱
</p>
