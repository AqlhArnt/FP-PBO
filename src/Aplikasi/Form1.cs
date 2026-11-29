using Logika;

namespace Aplikasi;

public partial class Form1 : Form
{
    private readonly TrashSortingGame _permainan;
    private readonly Label _lblJudul;
    private readonly Label _lblInfo;
    private readonly Label _lblSampah;
    private readonly Label _lblUmpanBalik;
    private readonly Button _btnOrganik;
    private readonly Button _btnAnorganik;
    private readonly Button _btnUlangi;

    public Form1()
    {
        Text = "Eco Kids - Trash Sorting";
        Size = new Size(800, 500);
        MinimumSize = new Size(720, 460);

        var fontUtama = new Font("Segoe UI", 14F, FontStyle.Regular, GraphicsUnit.Point);
        var fontJudul = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
        var fontSampah = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);

        _lblJudul = new Label
        {
            Text = "Eco Kids: Pilah Sampah Organik & Anorganik",
            Font = fontJudul,
            Location = new Point(30, 20),
            Size = new Size(720, 36)
        };

        _lblInfo = new Label
        {
            Font = fontUtama,
            Location = new Point(30, 68),
            Size = new Size(720, 30)
        };

        _lblSampah = new Label
        {
            Font = fontSampah,
            Location = new Point(30, 115),
            Size = new Size(720, 40)
        };

        _btnOrganik = new Button
        {
            Text = "Sampah Organik",
            Font = fontUtama,
            Location = new Point(30, 170),
            Size = new Size(210, 50)
        };
        _btnOrganik.Click += (_, _) => ProsesJawaban(KategoriSampah.Organik);

        _btnAnorganik = new Button
        {
            Text = "Sampah Anorganik",
            Font = fontUtama,
            Location = new Point(260, 170),
            Size = new Size(220, 50)
        };
        _btnAnorganik.Click += (_, _) => ProsesJawaban(KategoriSampah.Anorganik);

        _lblUmpanBalik = new Label
        {
            Text = "Pilih kategori sampah untuk memulai latihan.",
            Font = fontUtama,
            Location = new Point(30, 240),
            Size = new Size(720, 110)
        };

        _btnUlangi = new Button
        {
            Text = "Main Lagi",
            Font = fontUtama,
            Location = new Point(30, 365),
            Size = new Size(160, 45),
            Visible = false
        };
        _btnUlangi.Click += (_, _) => MulaiSesiBaru();

        Controls.AddRange(new Control[]
        {
            _lblJudul,
            _lblInfo,
            _lblSampah,
            _btnOrganik,
            _btnAnorganik,
            _lblUmpanBalik,
            _btnUlangi
        });

        _permainan = BuatPermainan();
        PerbaruiTampilan();
    }

    private static TrashSortingGame BuatPermainan()
    {
        var soalLevel1 = new List<Sampah>
        {
            new SampahOrganik("Daun Kering", "Dapat membusuk menjadi kompos alami."),
            new SampahAnorganik("Botol Plastik", "Perlu dipilah untuk didaur ulang."),
            new SampahOrganik("Sisa Kulit Buah", "Berasal dari bahan alami yang mudah terurai."),
            new SampahAnorganik("Kaleng Minuman", "Terbuat dari logam yang dapat didaur ulang.")
        };

        var level = new LevelPermainan(1, soalLevel1);
        IPenilaian penilaian = new PenilaianTrashSorting();
        return new TrashSortingGame(level, penilaian);
    }

    private void MulaiSesiBaru()
    {
        var permainanBaru = BuatPermainan();
        // Perbarui tampilan dengan sesi baru
        typeof(Form1)
            .GetField("_permainan", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(this, permainanBaru);

        _lblUmpanBalik.Text = "Sesi baru dimulai. Pilih kategori yang tepat.";
        _btnUlangi.Visible = false;
        PerbaruiTampilan();
    }

    private void ProsesJawaban(KategoriSampah pilihan)
    {
        if (_permainan.SudahSelesai)
            return;

        var (_, umpanBalik) = _permainan.JawabSoal(pilihan);
        _lblUmpanBalik.Text = umpanBalik;
        PerbaruiTampilan();
    }

    private void PerbaruiTampilan()
    {
        int totalSoal = _permainan.Level.DaftarSoal.Count;
        _lblInfo.Text = $"Level {_permainan.Level.NomorLevel} | Skor: {_permainan.SkorSaatIni}";

        if (_permainan.SudahSelesai)
        {
            _lblSampah.Text = "Sesi Selesai!";
            _btnOrganik.Enabled = false;
            _btnAnorganik.Enabled = false;
            _btnUlangi.Visible = true;
            _lblUmpanBalik.Text += $"\nSkor akhir kamu: {_permainan.SkorSaatIni} poin.";
            return;
        }

        var soalSaatIni = _permainan.AmbilSoalAktif();
        _lblSampah.Text = $"Soal {_permainan.IndeksSoal + 1}/{totalSoal}: {soalSaatIni?.Nama}";
        _btnOrganik.Enabled = true;
        _btnAnorganik.Enabled = true;
    }
}