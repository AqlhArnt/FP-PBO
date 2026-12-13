namespace Logika;

public class LevelPermainan
{
    private readonly List<Sampah> _daftarSoal;

    public int NomorLevel { get; }
    public IReadOnlyList<Sampah> DaftarSoal => _daftarSoal.AsReadOnly();

    public LevelPermainan(int nomorLevel, IEnumerable<Sampah> daftarSoal)
    {
        if (nomorLevel < 1 || nomorLevel > 3)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level harus antara 1 sampai 3.");
        if (daftarSoal is null)
            throw new ArgumentNullException(nameof(daftarSoal));

        var listSoal = daftarSoal.ToList();
        if (listSoal.Count == 0)
            throw new ArgumentException("Daftar soal tidak boleh kosong.", nameof(daftarSoal));

        NomorLevel = nomorLevel;
        _daftarSoal = listSoal;
    }
}

public abstract class Permainan
{
    private readonly IPenilaian _penilaian;
    private int _skorSaatIni;
    private int _indeksSoal;

    public event EventHandler<int>? SkorBerubah;

    public LevelPermainan Level { get; }
    public int SkorSaatIni
    {
        get => _skorSaatIni;
        private set => _skorSaatIni = value;
    }
    public int IndeksSoal => _indeksSoal;
    public bool SudahSelesai => _indeksSoal >= Level.DaftarSoal.Count;

    protected Permainan(LevelPermainan level, IPenilaian penilaian)
    {
        Level = level ?? throw new ArgumentNullException(nameof(level));
        _penilaian = penilaian ?? throw new ArgumentNullException(nameof(penilaian));
        _skorSaatIni = 0;
        _indeksSoal = 0;
    }

    public Sampah? AmbilSoalAktif()
    {
        if (SudahSelesai)
            return null;

        return Level.DaftarSoal[_indeksSoal];
    }

    public (bool Benar, string UmpanBalik) JawabSoal(KategoriSampah pilihanPengguna)
    {
        if (!Enum.IsDefined(typeof(KategoriSampah), pilihanPengguna))
            throw new JawabanTidakValidException("Kategori sampah yang dipilih tidak valid.");

        var soalAktif = AmbilSoalAktif()
            ?? throw new InvalidOperationException("Semua soal pada level ini sudah dijawab.");

        bool benar = PeriksaJawaban(soalAktif, pilihanPengguna);
        int poin = _penilaian.HitungSkor(benar, Level.NomorLevel);
        SkorSaatIni += poin;
        _indeksSoal++;

        SkorBerubah?.Invoke(this, SkorSaatIni);

        string umpanBalik = benar
            ? $"Benar! (+{poin} poin) {soalAktif.GetPenjelasanEdukasi()}"
            : $"Belum tepat. {soalAktif.GetPenjelasanEdukasi()}";

        return (benar, umpanBalik);
    }

    protected abstract bool PeriksaJawaban(Sampah soal, KategoriSampah pilihanPengguna);
}

public class TrashSortingGame : Permainan
{
    public TrashSortingGame(LevelPermainan level, IPenilaian penilaian)
        : base(level, penilaian)
    {
    }

    protected override bool PeriksaJawaban(Sampah soal, KategoriSampah pilihanPengguna)
    {
        return soal.Kategori == pilihanPengguna;
    }
}