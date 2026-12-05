using System.ComponentModel;
using ImageClassifier.Services;
using ImageClassifier.UI.Controls;

namespace ImageClassifier.UI;

/// <summary>"Nesne Öğret" penceresi: bir ad ve o nesnenin fotoğraflarını toplar.</summary>
[DesignerCategory("Code")]
internal sealed class TeachForm : Form
{
    private const int Recommended = 20;

    private readonly string _datasetDirectory;
    private readonly List<string> _files = new();
    private readonly TextBox _name = new();
    private readonly ListView _list = new();
    private readonly ImageList _thumbnails = new() { ImageSize = new Size(72, 72), ColorDepth = ColorDepth.Depth32Bit };
    private readonly Label _status = new();
    private readonly NeonButton _save = new() { Text = "Kaydet ve Eğit", Primary = true, Glyph = "", AutoSize = true };

    public string ObjectName => _name.Text.Trim();

    public IReadOnlyList<string> Files => _files;

    public TeachForm(string datasetDirectory)
    {
        _datasetDirectory = datasetDirectory;

        Text = "Nesne Öğret";
        Font = new Font("Segoe UI", 9.5F);
        AutoScaleDimensions = new SizeF(7F, 17F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(760, 520);
        MinimumSize = new Size(560, 440);
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Theme.Background;
        TitleBar.Apply(this);
        ForeColor = Theme.Text;
        MinimizeBox = false;
        ShowInTaskbar = false;
        KeyPreview = true;

        var help = new Label
        {
            AutoSize = true,
            Dock = DockStyle.Fill,
            ForeColor = Theme.Muted,
            Text = $"Nesnenin adını yazın, farklı açı, uzaklık ve ışıkta çekilmiş fotoğraflarını ekleyin.\n" +
                   "İnternetteki resme sağ tıklayıp \"Resmi kopyala\" dedikten sonra Ctrl+V ile de ekleyebilirsiniz.\n" +
                   $"En az {ModelTrainerService.MinimumImagesPerCategory}, iyi sonuç için {Recommended}+ fotoğraf."
        };
        _name.Dock = DockStyle.Fill;
        _name.BackColor = Theme.Surface;
        _name.ForeColor = Theme.Text;
        _name.BorderStyle = BorderStyle.FixedSingle;
        _name.Font = new Font("Segoe UI", 12F);
        _name.PlaceholderText = "Nesne adı (örn. Kalem)";
        _name.TextChanged += (_, _) => UpdateStatus();

        _list.Dock = DockStyle.Fill;
        _list.View = View.LargeIcon;
        _list.LargeImageList = _thumbnails;
        _list.BackColor = Theme.Surface;
        _list.ForeColor = Theme.Muted;
        _list.BorderStyle = BorderStyle.None;
        _list.AllowDrop = true;
        _list.DragEnter += (_, e) =>
            e.Effect = e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;
        _list.DragDrop += (_, e) =>
        {
            if (e.Data?.GetData(DataFormats.FileDrop) is string[] dropped)
            {
                // Sürükleyen uygulama beklemesin diye ekleme olaydan sonra yapılır.
                BeginInvoke(() => AddFiles(dropped));
            }
        };

        var add = new NeonButton { Text = "Fotoğraf Ekle...", Glyph = "", AutoSize = true };
        add.Click += (_, _) =>
        {
            using var dialog = new OpenFileDialog
            {
                Title = "Nesnenin fotoğraflarını seçin",
                Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp",
                Multiselect = true
            };
            if (dialog.ShowDialog(this) == DialogResult.OK)
            {
                AddFiles(dialog.FileNames);
            }
        };
        var paste = new NeonButton { Text = "Yapıştır (Ctrl+V)", Glyph = "", AutoSize = true };
        paste.Click += (_, _) => PasteImages();
        var clear = new NeonButton { Text = "Listeyi Temizle", Glyph = "", AutoSize = true };
        clear.Click += (_, _) =>
        {
            _files.Clear();
            _list.Items.Clear();
            _thumbnails.Images.Clear();
            UpdateStatus();
        };
        _save.Click += (_, _) => Confirm();

        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
        buttons.Controls.AddRange(new Control[] { add, paste, clear, _save });
        _status.AutoSize = true;
        _status.Dock = DockStyle.Fill;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, Padding = new Padding(14), ColumnCount = 1, RowCount = 5 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        foreach (var style in new[] { SizeType.AutoSize, SizeType.AutoSize, SizeType.Percent, SizeType.AutoSize, SizeType.AutoSize })
        {
            layout.RowStyles.Add(new RowStyle(style, 100F));
        }

        layout.Controls.Add(help, 0, 0);
        layout.Controls.Add(_name, 0, 1);
        layout.Controls.Add(_list, 0, 2);
        layout.Controls.Add(_status, 0, 3);
        layout.Controls.Add(buttons, 0, 4);
        Controls.Add(layout);

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        };
        UpdateStatus();
    }

    /// <summary>Ctrl+V panodaki resmi ekler; ad kutusuna metin yapıştırma bozulmaz.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.V) && !(_name.Focused && Clipboard.ContainsText() && !Clipboard.ContainsImage()))
        {
            PasteImages();
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private void PasteImages()
    {
        try
        {
            var files = ClipboardImages.Read();
            if (files.Count == 0)
            {
                throw new ImageClassifierException(
                    "Panoda görüntü yok.\nResme sağ tıklayıp \"Resmi kopyala\" seçin (\"Resim adresini kopyala\" değil).");
            }

            AddFiles(files);
        }
        catch (ImageClassifierException ex)
        {
            MessageBox.Show(this, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    internal void AddFiles(IEnumerable<string> files)
    {
        var rejected = 0;
        foreach (var file in files.Where(f => !_files.Contains(f, StringComparer.OrdinalIgnoreCase)))
        {
            try
            {
                using var image = ImageFileLoader.Load(file);
                _thumbnails.Images.Add(new Bitmap(image.Bitmap, _thumbnails.ImageSize));
                _files.Add(file);
                _list.Items.Add(new ListViewItem(Path.GetFileName(file), _thumbnails.Images.Count - 1));
            }
            catch (ImageClassifierException)
            {
                rejected++;
            }
        }

        UpdateStatus();
        if (rejected > 0)
        {
            MessageBox.Show(this, $"{rejected} dosya geçerli bir görüntü olmadığı için eklenmedi.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private int Total => _files.Count + DatasetService.CountImages(_datasetDirectory, _name.Text);

    private void UpdateStatus()
    {
        var existing = DatasetService.CountImages(_datasetDirectory, _name.Text);
        _status.Text = $"Seçilen: {_files.Count} fotoğraf" +
                       (existing > 0 ? $"  •  Bu adla zaten {existing} görüntü var" : string.Empty);
        _status.ForeColor = Total >= Recommended ? Theme.Success : Theme.Warning;
        _save.Enabled = _files.Count > 0 && ObjectName.Length > 0 && Total >= ModelTrainerService.MinimumImagesPerCategory;
    }

    private void Confirm()
    {
        try
        {
            DatasetService.ValidateName(_name.Text);
        }
        catch (ImageClassifierException ex)
        {
            MessageBox.Show(this, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        DialogResult = DialogResult.OK;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _thumbnails.Dispose();
        }

        base.Dispose(disposing);
    }
}
