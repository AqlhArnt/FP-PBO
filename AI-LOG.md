# AI-LOG

Catatan penggunaan AI generatif selama perencanaan dan pengembangan aplikasi **Eco Kids** (Kelompok 16). Seluruh hasil yang digunakan telah diperiksa, disesuaikan, diuji, dan dipahami oleh masing-masing anggota.

---

## 1. Joel Angga Fransmartua Manalu (5025251212)

### Perancangan Antarmuka Dashboard, Eco Learning, dan Form Permainan (Pos M2–M3)
- **Prompt ringkas:** "Bantu merancang tata letak Windows Forms C# untuk Dashboard, halaman materi Eco Learning, dan tampilan permainan Trash Sorting yang ramah siswa kelas 4 SD."
- **Bagian yang dipakai:** Referensi penyusunan komponen `TableLayoutPanel`, `FlowLayoutPanel`, pembagian kartu menu pada `DashboardForm.cs`, struktur panel materi pada `LearningForm.cs`, serta kerangka kontrol label/tombol pada `Form1.cs`.
- **Diubah / disesuaikan:** Menyesuaikan palet warna hijau-putih ramah anak, menyusun teks materi IPAS kelas 4 SD berdasarkan buku rujukan Kemendikbudristek, menyusun 30 butir soal ke dalam 3 level pada `Form1.cs`, serta menguji navigasi antar-form secara manual.

---

## 2. Muhammad Aqilah Arianto (5025251203)

### Kerangka Inti Logika OOP (Pos M2)
- **Prompt ringkas:** "Bantu menyusun kerangka awal solusi .NET 8 (`src/Logika` dan `src/Aplikasi`) serta kelas `Sampah`, `IPenilaian`, dan `Permainan` untuk alur Trash Sorting."
- **Bagian yang dipakai:** Struktur proyek `Logika` dan `Aplikasi`, serta rancangan dasar kelas `Sampah`, `SampahOrganik`, `SampahAnorganik`, `IPenilaian`, `PenilaianTrashSorting`, `LevelPermainan`, `Permainan`, dan `TrashSortingGame`.
- **Diubah / disesuaikan:** Menyesuaikan target framework ke `net8.0-windows`, menambahkan validasi enkapsulasi dan penjelasan edukatif pada tiap turunan `Sampah`, serta memverifikasi kompilasi dan eksekusi menggunakan `dotnet build` dan `dotnet run`.

### Penyempurnaan OOP (K5–K6), Penyimpanan Progres JSON, dan Penyesuaian Font 14 pt (Pos Akhir)
- **Prompt ringkas:** "Bantu melengkapi `PenyimpananJson` (`IPenyimpanan` dan `IDisposable`), custom exception, event `SkorBerubah` di `src/Logika`, integrasinya ke `Form1.cs`, serta penyesuaian ukuran font minimal 14 pt pada `DashboardForm.cs` dan `LearningForm.cs`."
- **Bagian yang dipakai:** Struktur file `PenyimpananProgres.cs` (`JawabanTidakValidException`, `DataProgresException`, `IPenyimpanan`, `PenyimpananJson`), penambahan `event SkorBerubah` pada `Permainan.cs`, konstruktor berantai `: this(...)` pada `Sampah.cs`, serta penyesuaian ukuran font dan tinggi panel pada `DashboardForm.cs` dan `LearningForm.cs`.
- **Diubah / disesuaikan:** Menyambungkan penyimpanan progres ke `%AppData%\EcoKids\progres.json` pada `Form1.cs`, menguji skenario progres tersimpan dan penanganan berkas JSON rusak secara manual, menghapus berkas template kosong `Class1.cs`, serta membangun paket rilis mandiri `EcoKids-win-x64.zip` via `dotnet publish`.

---