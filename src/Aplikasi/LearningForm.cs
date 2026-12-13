using System.Drawing;

namespace Aplikasi;

public class LearningForm : Form
{
    public LearningForm()
    {
        Text = "Eco Kids - Eco Learning";
        StartPosition = FormStartPosition.CenterParent;
        Size = new Size(980, 700);
        MinimumSize = new Size(880, 620);
        BackColor = Color.FromArgb(248, 250, 246);
        Font = new Font("Segoe UI", 14F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(30)
        };
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 55));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 52));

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
            Padding = new Padding(20)
        };

        materi.Controls.Add(BuatBagian(
            "1. Sampah Organik",
            "Sampah organik berasal dari makhluk hidup dan umumnya dapat terurai secara alami." +
            Environment.NewLine +
            "Contoh: daun kering, sisa sayuran, kulit buah, dan sisa makanan." +
            Environment.NewLine +
            "Salah satu cara mengelolanya adalah mengolah bahan organik menjadi kompos."));

        materi.Controls.Add(BuatBagian(
            "2. Sampah Anorganik",
            "Sampah anorganik mencakup bahan seperti plastik, kaca, dan logam yang sulit terurai alami." +
            Environment.NewLine +
            "Contoh: botol plastik, kaleng minuman, dan botol kaca." +
            Environment.NewLine +
            "Sampah ini perlu dipilah dan dapat digunakan kembali atau didaur ulang."));

        materi.Controls.Add(BuatBagian(
            "3. Mengenal Prinsip 3R",
            "REDUCE: mengurangi penggunaan barang yang berpotensi menjadi sampah (mis. bawa botol minum sendiri)." +
            Environment.NewLine +
            "REUSE: memakai kembali barang yang masih layak (mis. wadah bekas)." +
            Environment.NewLine +
            "RECYCLE: mendaur ulang bahan bekas menjadi barang yang berguna."));

        var note = new Label
        {
            Text = "Ingat: buang sampah sesuai jenisnya dan pilih cara pengelolaan yang tepat.",
            Dock = DockStyle.Fill,
            ForeColor = Color.FromArgb(47, 100, 60),
            Font = new Font("Segoe UI", 14F, FontStyle.Italic),
            TextAlign = ContentAlignment.MiddleLeft
        };

        var back = new Button
        {
            Text = "Kembali ke Dashboard",
            Dock = DockStyle.Right,
            Width = 260,
            BackColor = Color.FromArgb(47, 125, 79),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold)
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
            Width = 850,
            Height = 195,
            Margin = new Padding(0, 0, 0, 16),
            Padding = new Padding(14),
            BackColor = Color.FromArgb(242, 248, 240),
            BorderStyle = BorderStyle.FixedSingle
        };

        var heading = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 16F, FontStyle.Bold),
            ForeColor = Color.FromArgb(47, 125, 79),
            Location = new Point(14, 10),
            Size = new Size(800, 32)
        };

        var body = new Label
        {
            Text = isi,
            Font = new Font("Segoe UI", 14F),
            ForeColor = Color.FromArgb(45, 50, 45),
            Location = new Point(14, 46),
            Size = new Size(810, 132)
        };

        panel.Controls.Add(heading);
        panel.Controls.Add(body);
        return panel;
    }
}