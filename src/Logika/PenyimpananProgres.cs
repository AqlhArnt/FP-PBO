using System.IO;
using System.Text.Json;

namespace Logika;

public class JawabanTidakValidException : Exception
{
    public JawabanTidakValidException(string message)
        : base(message)
    {
    }

    public JawabanTidakValidException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public class DataProgresException : Exception
{
    public DataProgresException(string message)
        : base(message)
    {
    }

    public DataProgresException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}

public class DataProgres
{
    public int SkorTerakhir { get; set; }
    public int LevelTertinggiSelesai { get; set; }
}

public interface IPenyimpanan
{
    void Simpan(DataProgres progres);
    DataProgres Muat();
}

public sealed class PenyimpananJson : IPenyimpanan, IDisposable
{
    private readonly string _pathFile;
    private readonly SemaphoreSlim _semaphore = new(1, 1);
    private bool _disposed;

    public PenyimpananJson(string? direktoriKhusus = null)
    {
        string folderDasar = string.IsNullOrWhiteSpace(direktoriKhusus)
            ? Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "EcoKids")
            : direktoriKhusus;

        _pathFile = Path.Combine(folderDasar, "progres.json");
    }

    public string PathFile => _pathFile;

    public void Simpan(DataProgres progres)
    {
        CekSudahDispose();
        if (progres is null)
            throw new ArgumentNullException(nameof(progres));
        if (progres.SkorTerakhir < 0)
            throw new DataProgresException("Skor tidak boleh bernilai negatif.");

        _semaphore.Wait();
        try
        {
            string? folder = Path.GetDirectoryName(_pathFile);
            if (!string.IsNullOrWhiteSpace(folder))
                Directory.CreateDirectory(folder);

            var opsi = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(progres, opsi);
            File.WriteAllText(_pathFile, json);
        }
        catch (DataProgresException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataProgresException("Gagal menyimpan data progres ke berkas JSON.", ex);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public DataProgres Muat()
    {
        CekSudahDispose();

        _semaphore.Wait();
        try
        {
            if (!File.Exists(_pathFile))
                return new DataProgres();

            string json = File.ReadAllText(_pathFile);
            if (string.IsNullOrWhiteSpace(json))
                return new DataProgres();

            var data = JsonSerializer.Deserialize<DataProgres>(json);
            if (data is null || data.SkorTerakhir < 0 || data.LevelTertinggiSelesai < 0)
                throw new DataProgresException("Format atau isi berkas progres tidak valid.");

            return data;
        }
        catch (DataProgresException)
        {
            throw;
        }
        catch (Exception ex)
        {
            throw new DataProgresException("Gagal memuat data progres dari berkas JSON.", ex);
        }
        finally
        {
            _semaphore.Release();
        }
    }

    private void CekSudahDispose()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PenyimpananJson));
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;
        _semaphore.Dispose();
    }
}