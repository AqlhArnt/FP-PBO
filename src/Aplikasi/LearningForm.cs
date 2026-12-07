using System.Drawing;

namespace Aplikasi;

public class LearningForm : Form
{
    public LearningForm()
    {
        Text = "Eco Kids - Eco Learning";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(900, 680);
        MinimumSize = new Size(800, 600);
        BackColor = Color.FromArgb(248, 250, 246);
        Font = new Font("Segoe UI", 12F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(35)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 70));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 35));

        var title = new Label
        {
            Text = "ECO LEARNING",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 23F, FontStyle.Bold),
            ForeColor = Color.FromArgb(47, 125, 79),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var materi = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.TopDown,
            WrapContents = false,
            AutoScroll = true,
            BackColor = Color.White,
            Padding = new Padding(22)
        };

        materi.Controls.Add(BuatBagian(
            "1. Sampah Organik",
            "Sampah organik berasal dari makhluk hidup dan umumnya dapat terurai secara alami.\\nContoh: daun kering, sisa sayuran, kulit buah, dan sisa makanan.\\nSalah satu cara mengelolanya adalah mengolah bahan organik menjadi kompos."));

        materi.Controls.Add(BuatBagian(
            "2. Sampah Anorganik",
            "Sampah anorganik mencakup bahan seperti plastik, kaca, dan logam yang membutuhkan waktu lama untuk terurai.\\nContoh: botol plastik, kaleng minuman, dan botol kaca.\\nSampah ini perlu dipilah dan dapat disalurkan untuk digunakan kembali atau didaur ulang."));

        materi.Controls.Add(BuatBagian(
            "3. Mengenal prinsip 3R",
            "REDUCE: mengurangi penggunaan barang yang berpotensi menjadi sampah, misalnya membawa botol minum sendiri.\\nREUSE: menggunakan kembali barang yang masih layak, misalnya memakai kembali wadah.\\nRECYCLE: mendaur ulang bahan bekas menjadi barang atau bahan yang berguna."));

        var note = new Label
        {
            Text = "Ingat: buang sampah sesuai jenisnya dan pilih cara pengelolaan yang tepat.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(47, 100, 60),
            Font = new Font("Segoe UI", 11F, FontStyle.Italic),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var back = new Button
        {
            Text = "Kembali ke Dashboard",
            Dock = DockStyle.Right,
            Width = 220,
            BackColor = Color.FromArgb(47, 125, 79),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 11F, FontStyle.Bold)
        };
        back.FlatAppearance.BorderSize = 0;
        back.Click += (_, _) => Close();

        root.Controls.Add(title, 0, 0);
        root.Controls.Add(materi, 0, 1);
        root.Controls.Add(note, 0, 2);
        root.Controls.Add(back, 0, 3);
        Controls.Add(root);
    }

    private static Panel BuatBagian(string judul, string isi)
    {
        var panel = new Panel
        {
            Width = 770,
            Height = 145,
            Margin = new Padding(0, 0, 0, 15),
            Padding = new Padding(12),
            BackColor = Color.FromArgb(242, 248, 240),
            BorderStyle = BorderStyle.FixedSingle
        };

        var heading = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = Color.FromArgb(47, 125, 79),
            Location = new Point(12, 10),
            Size = new Size(720, 30)
        };

        var body = new Label
        {
            Text = isi.Replace("\\n", Environment.NewLine),
            Font = new Font("Segoe UI", 11F),
            ForeColor = Color.FromArgb(45, 50, 45),
            Location = new Point(14, 45),
            Size = new Size(720, 88)
        };

        panel.Controls.Add(heading);
        panel.Controls.Add(body);
        return panel;
    }
}
