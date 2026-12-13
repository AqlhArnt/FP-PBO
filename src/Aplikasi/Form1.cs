using System.Drawing;
using Logika;

namespace Aplikasi;

public partial class Form1 : Form
{
    private TrashSortingGame _permainan;

    private readonly Label _lblJudul;
    private readonly Label _lblInfo;
    private readonly Label _lblSampah;
    private readonly Label _lblUmpanBalik;

    private readonly Button _btnOrganik;
    private readonly Button _btnAnorganik;
    private readonly Button _btnLanjut;
    private readonly Button _btnUlangi;

    private int _levelSaatIni = 1;
    private int _skorTotal = 0;
    private bool _levelSudahDihitung = false;
    private string _statusSkorEvent = "Skor level: 0";

    public Form1()
    {
        Text = "Eco Kids - Trash Sorting";
        Size = new Size(880, 580);
        MinimumSize = new Size(820, 520);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(248, 250, 246);

        var fontUtama = new Font("Segoe UI", 14F);
        var fontJudul = new Font("Segoe UI", 20F, FontStyle.Bold);
        var fontSampah = new Font("Segoe UI", 17F, FontStyle.Bold);

        _lblJudul = new Label
        {
            Text = "ECO KIDS: PILAH SAMPAH",
            Font = fontJudul,
            ForeColor = Color.FromArgb(47, 125, 79),
            Location = new Point(30, 20),
            Size = new Size(800, 40)
        };

        _lblInfo = new Label
        {
            Font = fontUtama,
            Location = new Point(30, 72),
            Size = new Size(810, 40)
        };

        _lblSampah = new Label
        {
            Font = fontSampah,
            Location = new Point(30, 125),
            Size = new Size(810, 50)
        };

        _btnOrganik = new Button
        {
            Text = "Sampah Organik",
            Font = fontUtama,
            Location = new Point(30, 195),
            Size = new Size(230, 55),
            BackColor = Color.FromArgb(47, 125, 79),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        _btnAnorganik = new Button
        {
            Text = "Sampah Anorganik",
            Font = fontUtama,
            Location = new Point(280, 195),
            Size = new Size(245, 55),
            BackColor = Color.FromArgb(47, 125, 79),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        _lblUmpanBalik = new Label
        {
            Text = "Pilih kategori sampah yang tepat!",
            Font = fontUtama,
            Location = new Point(30, 275),
            Size = new Size(810, 115)
        };

        _btnLanjut = new Button
        {
            Text = "Lanjut Level Berikutnya",
            Font = fontUtama,
            Location = new Point(30, 415),
            Size = new Size(275, 52),
            Visible = false,
            BackColor = Color.FromArgb(47, 125, 79),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat
        };

        _btnUlangi = new Button
        {
            Text = "Main Lagi",
            Font = fontUtama,
            Location = new Point(30, 415),
            Size = new Size(190, 52),
            Visible = false
        };

        _btnOrganik.Click += (_, _) =>
            ProsesJawaban(KategoriSampah.Organik);

        _btnAnorganik.Click += (_, _) =>
            ProsesJawaban(KategoriSampah.Anorganik);

        _btnLanjut.Click += (_, _) =>
            LanjutLevel();

        _btnUlangi.Click += (_, _) =>
            MulaiUlang();

        Controls.AddRange(new Control[]
        {
            _lblJudul,
            _lblInfo,
            _lblSampah,
            _btnOrganik,
            _btnAnorganik,
            _lblUmpanBalik,
            _btnLanjut,
            _btnUlangi
        });

        _permainan = BuatPermainan(1);
        MuatProgresAwal();
        PerbaruiTampilan();
    }

    // DATA 3 LEVEL, TOTAL 30 SOAL
    private static List<Sampah> AmbilSoal(int nomorLevel)
    {
        return nomorLevel switch
        {
            1 => new List<Sampah>
            {
                new SampahOrganik(
                    "Daun Kering",
                    "Daun dapat diolah menjadi kompos."),

                new SampahAnorganik(
                    "Botol Plastik",
                    "Botol plastik dapat didaur ulang."),

                new SampahOrganik(
                    "Kulit Pisang",
                    "Kulit pisang dapat terurai secara alami."),

                new SampahAnorganik(
                    "Kaleng Minuman",
                    "Kaleng logam dapat didaur ulang."),

                new SampahOrganik(
                    "Sisa Sayuran",
                    "Sisa sayuran dapat dijadikan kompos."),

                new SampahAnorganik(
                    "Botol Kaca",
                    "Kaca dapat diproses untuk digunakan kembali."),

                new SampahOrganik(
                    "Ranting Pohon",
                    "Ranting berasal dari tumbuhan dan dapat terurai."),

                new SampahAnorganik(
                    "Sedotan Plastik",
                    "Sedotan plastik sulit terurai secara alami."),

                new SampahOrganik(
                    "Kulit Jeruk",
                    "Kulit jeruk merupakan sisa bahan alami."),

                new SampahAnorganik(
                    "Bungkus Plastik",
                    "Bungkus plastik perlu dipilah dan dikelola.")
            },

            2 => new List<Sampah>
            {
                new SampahOrganik(
                    "Cangkang Telur",
                    "Cangkang telur dapat dimanfaatkan sebagai kompos."),

                new SampahAnorganik(
                    "Styrofoam",
                    "Styrofoam sulit terurai dan perlu dikelola khusus."),

                new SampahOrganik(
                    "Ampas Kopi",
                    "Ampas kopi dapat dimanfaatkan sebagai kompos."),

                new SampahAnorganik(
                    "Kemasan Snack",
                    "Kemasan snack umumnya terbuat dari bahan campuran plastik."),

                new SampahOrganik(
                    "Tulang Ikan",
                    "Tulang ikan berasal dari makhluk hidup dan dapat terurai."),

                new SampahAnorganik(
                    "Pecahan Kaca",
                    "Pecahan kaca perlu dipilah dan didaur ulang dengan aman."),

                new SampahOrganik(
                    "Bunga Layu",
                    "Bunga yang layu dapat terurai secara alami."),

                new SampahAnorganik(
                    "Kantong Plastik",
                    "Kantong plastik membutuhkan waktu lama untuk terurai."),

                new SampahOrganik(
                    "Serbuk Kayu",
                    "Serbuk kayu berasal dari tumbuhan."),

                new SampahAnorganik(
                    "Aluminium",
                    "Aluminium merupakan logam yang dapat didaur ulang.")
            },

            3 => new List<Sampah>
            {
                new SampahOrganik(
                    "Kulit Jagung",
                    "Kulit jagung berasal dari tumbuhan dan dapat dijadikan kompos."),

                new SampahAnorganik(
                    "Aluminium Foil",
                    "Aluminium foil termasuk bahan logam yang perlu dipilah."),

                new SampahOrganik(
                    "Sisa Nasi",
                    "Sisa nasi merupakan bahan organik yang dapat terurai."),

                new SampahAnorganik(
                    "Ban Bekas",
                    "Ban bekas terbuat dari karet dan perlu dikelola khusus."),

                new SampahOrganik(
                    "Daun Teh",
                    "Daun teh bekas dapat dimanfaatkan sebagai kompos."),

                new SampahAnorganik(
                    "Pipa PVC",
                    "Pipa PVC merupakan bahan plastik yang sulit terurai."),

                new SampahOrganik(
                    "Kulit Singkong",
                    "Kulit singkong berasal dari tumbuhan dan dapat terurai."),

                new SampahAnorganik(
                    "Kaleng Aluminium",
                    "Kaleng aluminium dapat dilebur dan didaur ulang."),

                new SampahOrganik(
                    "Sisa Roti",
                    "Sisa roti berasal dari bahan organik dan dapat terurai."),

                new SampahAnorganik(
                    "Botol Plastik Bekas",
                    "Botol plastik perlu dipilah agar dapat didaur ulang.")
            },

            _ => throw new ArgumentOutOfRangeException(
                nameof(nomorLevel),
                "Level hanya tersedia dari 1 sampai 3.")
        };
    }

    // MEMBUAT PERMAINAN & MELANGGANI EVENT SKOR
    private TrashSortingGame BuatPermainan(int nomorLevel)
    {
        var daftarSoal = AmbilSoal(nomorLevel);

        var level = new LevelPermainan(
            nomorLevel,
            daftarSoal
        );

        IPenilaian penilaian = new PenilaianTrashSorting();

        var game = new TrashSortingGame(level, penilaian);
        _statusSkorEvent = "Skor level: 0";
        game.SkorBerubah += OnSkorBerubah;
        return game;
    }

    private void OnSkorBerubah(object? sender, int skorBaru)
    {
        _statusSkorEvent = $"Skor level: {skorBaru}";
        PerbaruiTampilan();
    }

    private void MuatProgresAwal()
    {
        try
        {
            using var penyimpanan = new PenyimpananJson();
            DataProgres progres = penyimpanan.Muat();
            if (progres.SkorTerakhir > 0)
            {
                _lblUmpanBalik.Text =
                    $"Progres tersimpan: skor terakhir {progres.SkorTerakhir} poin (level tertinggi {progres.LevelTertinggiSelesai}).";
            }
        }
        catch (DataProgresException ex)
        {
            _lblUmpanBalik.Text = $"Peringatan progres: {ex.Message}";
        }
    }

    private void SimpanProgresSekarang(int levelSelesai)
    {
        try
        {
            using var penyimpanan = new PenyimpananJson();
            penyimpanan.Simpan(new DataProgres
            {
                SkorTerakhir = _skorTotal,
                LevelTertinggiSelesai = levelSelesai
            });
        }
        catch (DataProgresException ex)
        {
            _lblUmpanBalik.Text += $"{Environment.NewLine}Gagal menyimpan progres: {ex.Message}";
        }
    }

    // MEMPROSES JAWABAN
    private void ProsesJawaban(KategoriSampah pilihan)
    {
        if (_permainan.SudahSelesai)
            return;

        try
        {
            var (_, umpanBalik) = _permainan.JawabSoal(pilihan);
            _lblUmpanBalik.Text = umpanBalik;

            if (_permainan.SudahSelesai && !_levelSudahDihitung)
            {
                _skorTotal += _permainan.SkorSaatIni;
                _levelSudahDihitung = true;

                SimpanProgresSekarang(_levelSaatIni);
                SelesaikanLevel();
            }

            PerbaruiTampilan();
        }
        catch (JawabanTidakValidException ex)
        {
            _lblUmpanBalik.Text = $"Pilihan tidak valid: {ex.Message}";
        }
    }

    // TAMPILAN SAAT LEVEL SELESAI
    private void SelesaikanLevel()
    {
        _btnOrganik.Enabled = false;
        _btnAnorganik.Enabled = false;

        if (_levelSaatIni < 3)
        {
            _lblSampah.Text = $"Level {_levelSaatIni} Selesai!";

            _lblUmpanBalik.Text +=
                $"\n\nSkor level: {_permainan.SkorSaatIni} poin." +
                $"\nTotal skor: {_skorTotal} poin.";

            _btnLanjut.Visible = true;
        }
        else
        {
            _lblSampah.Text = "SELAMAT! SEMUA LEVEL SELESAI!";

            _lblUmpanBalik.Text +=
                $"\n\nSkor akhir: {_skorTotal} poin." +
                "\nKamu sudah menyelesaikan 30 soal Trash Sorting!";

            _btnUlangi.Visible = true;
        }
    }

    // MELANJUTKAN LEVEL
    private void LanjutLevel()
    {
        if (_levelSaatIni >= 3)
            return;

        _levelSaatIni++;

        _permainan = BuatPermainan(_levelSaatIni);

        _levelSudahDihitung = false;

        _btnLanjut.Visible = false;
        _btnOrganik.Enabled = true;
        _btnAnorganik.Enabled = true;

        _lblUmpanBalik.Text =
            $"Selamat datang di Level {_levelSaatIni}!";

        PerbaruiTampilan();
    }

    // MENGULANG PERMAINAN
    private void MulaiUlang()
    {
        _levelSaatIni = 1;
        _skorTotal = 0;
        _levelSudahDihitung = false;

        _permainan = BuatPermainan(1);

        _btnUlangi.Visible = false;
        _btnLanjut.Visible = false;

        _btnOrganik.Enabled = true;
        _btnAnorganik.Enabled = true;

        _lblUmpanBalik.Text =
            "Permainan baru dimulai. Semangat belajar!";

        PerbaruiTampilan();
    }

    // MEMPERBARUI TAMPILAN
    private void PerbaruiTampilan()
    {
        int totalSoal = _permainan.Level.DaftarSoal.Count;

        _lblInfo.Text =
            $"Level {_levelSaatIni}/3 | " +
            $"Soal: {_permainan.IndeksSoal}/{totalSoal} | " +
            $"{_statusSkorEvent} | " +
            $"Total: {_skorTotal}";

        if (_permainan.SudahSelesai)
            return;

        var soalSaatIni = _permainan.AmbilSoalAktif();

        _lblSampah.Text =
            $"Soal {_permainan.IndeksSoal + 1}/{totalSoal}: " +
            soalSaatIni?.Nama;
    }
}