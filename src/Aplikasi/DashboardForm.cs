using System.Drawing;

namespace Aplikasi;

public class DashboardForm : Form
{
    private readonly Color hijau = Color.FromArgb(47, 125, 79);

    public DashboardForm()
    {
        Text = "Eco Kids - Dashboard";
        StartPosition = FormStartPosition.CenterScreen;
        MinimumSize = new Size(920, 680);
        Size = new Size(1040, 720);
        BackColor = Color.FromArgb(248, 250, 246);
        Font = new Font("Segoe UI", 14F);

        var root = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 4,
            Padding = new Padding(35),
            BackColor = BackColor
        };

        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 115));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 65));
        root.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50));

        // HEADER
        var header = new Panel
        {
            Dock = DockStyle.Fill
        };

        var title = new Label
        {
            Text = "ECO KIDS",
            Font = new Font("Segoe UI", 27F, FontStyle.Bold),
            ForeColor = hijau,
            AutoSize = true,
            Location = new Point(0, 4)
        };

        var subtitle = new Label
        {
            Text = "Belajar memilah sampah dan menjaga lingkungan jadi lebih seru!",
            Font = new Font("Segoe UI", 14F),
            ForeColor = Color.FromArgb(75, 85, 75),
            AutoSize = true,
            Location = new Point(3, 60)
        };

        header.Controls.Add(title);
        header.Controls.Add(subtitle);

        // WELCOME
        var welcome = new Label
        {
            Text = "Pilih kegiatan belajar:",
            Dock = DockStyle.Fill,
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = Color.FromArgb(45, 60, 48),
            TextAlign = ContentAlignment.MiddleLeft
        };

        // CARD CONTAINER
        var cards = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 2,
            RowCount = 2,
            Padding = new Padding(0, 8, 0, 8)
        };

        cards.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        cards.ColumnStyles.Add(
            new ColumnStyle(SizeType.Percent, 50));

        cards.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        cards.RowStyles.Add(
            new RowStyle(SizeType.Percent, 50));

        // ECO LEARNING
        cards.Controls.Add(
            BuatKartu(
                "🌱  ECO LEARNING",
                "Pelajari sampah organik, anorganik, dan prinsip 3R.",
                "Mulai Belajar",
                () =>
                {
                    using var form = new LearningForm();
                    form.ShowDialog(this);
                }
            ), 0, 0);

        // TRASH SORTING
        cards.Controls.Add(
            BuatKartu(
                "♻  TRASH SORTING",
                "Latihan mengelompokkan sampah sesuai jenisnya.",
                "Main Sekarang",
                () =>
                {
                    using var form = new Form1();
                    form.ShowDialog(this);
                }
            ), 1, 0);

        // ECO TRANSFORMATION
        cards.Controls.Add(
            BuatKartu(
                "🔄  ECO TRANSFORMATION",
                "Tantangan pemanfaatan barang bekas.",
                "Dalam Pengembangan",
                null
            ), 0, 1);

        // ECO QUIZ
        cards.Controls.Add(
            BuatKartu(
                "⭐  ECO QUIZ & POINTS",
                "Uji pemahaman dan kumpulkan poin belajar.",
                "Dalam Pengembangan",
                null
            ), 1, 1);

        // FOOTER
        var footer = new Label
        {
            Text = "Eco Kids • IPAS Kelas 4 SD • Belajar sambil menjaga bumi",
            Dock = DockStyle.Fill,
            TextAlign = ContentAlignment.MiddleCenter,
            ForeColor = Color.DimGray,
            Font = new Font("Segoe UI", 14F)
        };

        root.Controls.Add(header, 0, 0);
        root.Controls.Add(welcome, 0, 1);
        root.Controls.Add(cards, 0, 2);
        root.Controls.Add(footer, 0, 3);

        Controls.Add(root);
    }

    private Panel BuatKartu(
        string judul,
        string deskripsi,
        string teksTombol,
        Action? aksi)
    {
        var panel = new Panel
        {
            Dock = DockStyle.Fill,
            BackColor = Color.White,
            Margin = new Padding(10),
            Padding = new Padding(10),
            BorderStyle = BorderStyle.FixedSingle
        };

        var lblJudul = new Label
        {
            Text = judul,
            Font = new Font("Segoe UI", 15F, FontStyle.Bold),
            ForeColor = hijau,
            Location = new Point(18, 10),
            Size = new Size(420, 32)
        };

        var lblDeskripsi = new Label
        {
            Text = deskripsi,
            Font = new Font("Segoe UI", 14F),
            ForeColor = Color.FromArgb(70, 75, 70),
            Location = new Point(20, 44),
            Size = new Size(420, 56)
        };

        var tombol = new Button
        {
            Text = teksTombol,
            Font = new Font("Segoe UI", 14F, FontStyle.Bold),
            BackColor = aksi == null
                ? Color.LightGray
                : hijau,
            ForeColor = aksi == null
                ? Color.DimGray
                : Color.White,
            FlatStyle = FlatStyle.Flat,
            Location = new Point(20, 106),
            Size = new Size(255, 42),
            Enabled = aksi != null,
            Cursor = aksi == null
                ? Cursors.Default
                : Cursors.Hand
        };

        tombol.FlatAppearance.BorderSize = 0;

        if (aksi != null)
        {
            tombol.Click += (_, _) => aksi();
        }

        panel.Controls.Add(lblJudul);
        panel.Controls.Add(lblDeskripsi);
        panel.Controls.Add(tombol);

        return panel;
    }
}