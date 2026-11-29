namespace Logika;

public interface IPenilaian
{
    int HitungSkor(bool jawabanBenar, int nomorLevel);
}

public class PenilaianTrashSorting : IPenilaian
{
    public int HitungSkor(bool jawabanBenar, int nomorLevel)
    {
        if (nomorLevel <= 0)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level harus lebih besar dari nol.");

        return jawabanBenar ? 10 * nomorLevel : 0;
    }
}

public class PenilaianEcoTransformation : IPenilaian
{
    public int HitungSkor(bool jawabanBenar, int nomorLevel)
    {
        if (nomorLevel <= 0)
            throw new ArgumentOutOfRangeException(nameof(nomorLevel), "Nomor level harus lebih besar dari nol.");

        return jawabanBenar ? 15 + (5 * nomorLevel) : 0;
    }
}