namespace Logika;

public enum KategoriSampah
{
    Organik,
    Anorganik
}

public abstract class Sampah
{
    private readonly string _nama;
    private readonly string _penjelasan;

    public string Nama => _nama;
    public string Penjelasan => _penjelasan;
    public abstract KategoriSampah Kategori { get; }

    protected Sampah(string nama)
        : this(nama, "Pilahlah sampah sesuai jenisnya untuk menjaga kebersihan lingkungan.")
    {
    }

    protected Sampah(string nama, string penjelasan)
    {
        if (string.IsNullOrWhiteSpace(nama))
            throw new ArgumentException("Nama sampah tidak boleh kosong.", nameof(nama));
        if (string.IsNullOrWhiteSpace(penjelasan))
            throw new ArgumentException("Penjelasan sampah tidak boleh kosong.", nameof(penjelasan));

        _nama = nama.Trim();
        _penjelasan = penjelasan.Trim();
    }

    public abstract string GetPenjelasanEdukasi();

    public override string ToString()
    {
        return $"{Nama} ({Kategori})";
    }
}

public class SampahOrganik : Sampah
{
    public override KategoriSampah Kategori => KategoriSampah.Organik;

    public SampahOrganik(string nama)
        : base(nama, "Bahan organik dapat terurai secara alami atau diolah menjadi kompos.")
    {
    }

    public SampahOrganik(string nama, string penjelasan)
        : base(nama, penjelasan)
    {
    }

    public override string GetPenjelasanEdukasi()
    {
        return $"{Nama} termasuk sampah ORGANIK karena berasal dari makhluk hidup dan dapat terurai secara alami. {Penjelasan}";
    }
}

public class SampahAnorganik : Sampah
{
    public override KategoriSampah Kategori => KategoriSampah.Anorganik;

    public SampahAnorganik(string nama)
        : base(nama, "Bahan anorganik perlu dipilah agar dapat didaur ulang atau dikelola dengan aman.")
    {
    }

    public SampahAnorganik(string nama, string penjelasan)
        : base(nama, penjelasan)
    {
    }

    public override string GetPenjelasanEdukasi()
    {
        return $"{Nama} termasuk sampah ANORGANIK karena sulit terurai alami dan perlu dikelola atau didaur ulang. {Penjelasan}";
    }
}