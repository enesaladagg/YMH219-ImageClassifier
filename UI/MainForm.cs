using System.Text.Json;
using ImageClassifier.Interfaces;
using ImageClassifier.Models;
using ImageClassifier.Services;
using ImageClassifier.UI.Controls;

namespace ImageClassifier.UI;

/// <summary>Ana pencere. İş mantığı servislerde, burada yalnızca arayüz akışı vardır.</summary>
public partial class MainForm : Form
{
    private readonly IModelTrainerService _trainer;
    private readonly IImagePredictionService _predictor;
    private readonly SyntheticDatasetGenerator _generator = new();
    private readonly BatchPredictionService _batch;
    private readonly ReportExporterService _exporter = new();
    private readonly DatasetService _dataset = new();
    private readonly List<PredictionSummary> _batchResults = new();

    private PredictionSummary? _lastPrediction;
    private CancellationTokenSource? _batchCancellation;
    private string _datasetDirectory = AppPaths.Dataset;
    private bool _busy;

    public MainForm(IModelTrainerService trainer, IImagePredictionService predictor)
    {
        _trainer = trainer;
        _predictor = predictor;
        _batch = new BatchPredictionService(predictor);

        InitializeComponent();

        // AllowDrop, PictureBox üzerinde tasarımcıda görünmediği için burada açılır.
        ((Control)picturePreview).AllowDrop = true;
        picturePreview.DragEnter += PicturePreview_DragEnter;
        picturePreview.DragDrop += PicturePreview_DragDrop;
        labelDataset.Text = "Veri seti: " + _datasetDirectory;

        // Kaydırma çubukları koyu temaya uysun.
        textLog.HandleCreated += (_, _) => ThemeScrollBar(textLog);
        gridResults.HandleCreated += (_, _) =>
        {
            foreach (var bar in gridResults.Controls.OfType<ScrollBar>())
            {
                bar.HandleCreated += (_, _) => ThemeScrollBar(bar);
            }
        };
        ShowPage(pageRecognize);
    }

    [System.Runtime.InteropServices.DllImport("uxtheme.dll", CharSet = System.Runtime.InteropServices.CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr window, string appName, string? idList);

    private static void ThemeScrollBar(Control control)
    {
        if (control.IsHandleCreated)
        {
            _ = SetWindowTheme(control.Handle, Theme.IsLight ? "Explorer" : "DarkMode_Explorer", null);
        }
    }

    private void ButtonTheme_Click(object? sender, EventArgs e)
    {
        Theme.Toggle();
        ApplyTheme();
        ThemeScrollBar(textLog);
        foreach (var bar in gridResults.Controls.OfType<ScrollBar>())
        {
            ThemeScrollBar(bar);
        }

        foreach (var thumbnail in flowHistory.Controls.OfType<PictureBox>())
        {
            thumbnail.BackColor = Theme.SurfaceDeep;
        }

        // Tabloda satıra özel verilen renkler de yeni temaya göre yenilenir.
        for (var i = 0; i < gridResults.Rows.Count && i < _batchResults.Count; i++)
        {
            var summary = _batchResults[i];
            gridResults.Rows[i].DefaultCellStyle.ForeColor =
                !summary.IsSuccess ? Theme.Danger : summary.IsUncertain ? Theme.Warning : Color.Empty;
        }

        Invalidate(invalidateChildren: true);
    }

    private void ShowPage(Control page)
    {
        foreach (var (content, tab) in new[] { ((Control)pageRecognize, tabRecognize), (pageBatch, tabBatch), (pageTrain, tabTrain) })
        {
            content.Visible = content == page;
            tab.Primary = content == page;
            tab.Invalidate();
        }
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        UpdateControls();

        if (File.Exists(AppPaths.ModelFile))
        {
            await RunBusyAsync(ReloadModelAsync);
        }
        else
        {
            header.Status = "Model yok. Veri seti oluşturup \"Modeli Eğit\" düğmesine basın.";
        }
    }

    private void MainForm_FormClosing(object? sender, FormClosingEventArgs e)
    {
        if (_busy && _batchCancellation is null)
        {
            e.Cancel = true;
            ShowWarning("Devam eden bir işlem var. Lütfen bitmesini bekleyin.");
            return;
        }

        _batchCancellation?.Cancel();
    }

    private async void ButtonDemo_Click(object? sender, EventArgs e) => await RunBusyAsync(async () =>
    {
        _datasetDirectory = AppPaths.Dataset;
        labelDataset.Text = "Veri seti: " + _datasetDirectory;
        var count = await _generator.GenerateAsync(_datasetDirectory, new Progress<string>(AppendLog));
        AppendLog($"Demo veri seti hazır: {count} görüntü.");
    });

    private void ButtonDataset_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Alt klasörleri kategori olan veri seti klasörünü seçin",
            UseDescriptionForTitle = true
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            _datasetDirectory = dialog.SelectedPath;
            labelDataset.Text = "Veri seti: " + _datasetDirectory;
        }
    }

    private async void ButtonTrain_Click(object? sender, EventArgs e) => await RunBusyAsync(TrainAndReloadAsync);

    private async void ButtonTeach_Click(object? sender, EventArgs e) => await TeachAsync(Array.Empty<string>());

    private async Task TeachAsync(IReadOnlyList<string> initialFiles)
    {
        using var dialog = new TeachForm(_datasetDirectory);
        dialog.AddFiles(initialFiles);
        if (_busy)
        {
            return;
        }

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        var name = dialog.ObjectName;
        var files = dialog.Files.ToList();
        await RunBusyAsync(async () =>
        {
            var added = await Task.Run(() => _dataset.AddImages(_datasetDirectory, name, files));
            AppendLog($"\"{name}\" için {added} görüntü eklendi. Model yeniden eğitiliyor.");
            await TrainAndReloadAsync();
        });
    }

    private async Task TrainAndReloadAsync()
    {
        overlay.Begin("Model eğitiliyor");
        header.Status = "Model eğitiliyor...";
        // Eğitim sırasında bilgisayar donmasın diye işlem önceliği geçici olarak düşürülür.
        using var process = System.Diagnostics.Process.GetCurrentProcess();
        var priority = process.PriorityClass;
        process.PriorityClass = System.Diagnostics.ProcessPriorityClass.BelowNormal;
        try
        {
            await _trainer.TrainAsync(_datasetDirectory, AppPaths.ModelFile, new Progress<string>(ReportTraining));
        }
        finally
        {
            overlay.End();
            process.PriorityClass = priority;
            // Eğitim başarısız olsa da önceki model kullanımda kalır.
            header.Status = _predictor.IsModelLoaded ? DescribeModel() : "Model yok.";
        }

        await ReloadModelAsync();

        // Eski modelle üretilen sonuçlar artık geçerli değil.
        ClearPrediction();
        ClearBatch();
        toast.Pop($"✓ Eğitim tamamlandı: {_predictor.Labels.Count} sınıf hazır");
    }

    private async void ButtonOpenImage_Click(object? sender, EventArgs e)
    {
        using var dialog = new OpenFileDialog
        {
            Title = "Görüntü seçin",
            Filter = "Görüntü dosyaları|*.jpg;*.jpeg;*.png;*.bmp|Tüm dosyalar|*.*"
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await RunBusyAsync(() => ShowAndPredictAsync(dialog.FileName));
        }
    }

    private void PicturePreview_DragEnter(object? sender, DragEventArgs e) =>
        e.Effect = !_busy && e.Data?.GetDataPresent(DataFormats.FileDrop) == true ? DragDropEffects.Copy : DragDropEffects.None;

    private async void PicturePreview_DragDrop(object? sender, DragEventArgs e)
    {
        if (!_busy && e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } files)
        {
            await RunBusyAsync(() => ShowAndPredictAsync(files[0]));
        }
    }

    /// <summary>Görüntüyü önizler; model yüklüyse tahmin eder.</summary>
    private async Task ShowAndPredictAsync(string path)
    {
        ShowPage(pageRecognize);
        ClearPrediction();

        using (var image = ImageFileLoader.Load(path))
        {
            picturePreview.Image = new Bitmap(image.Bitmap);
            labelImageInfo.Text = $"{Path.GetFileName(path)}\n" +
                                  $"Çözünürlük: {image.Bitmap.Width} x {image.Bitmap.Height}   " +
                                  $"Boyut: {FormatSize(image.FileSizeBytes)}   Biçim: {image.Format}";
        }

        picturePreview.Scanning = true;
        PredictionSummary result;
        try
        {
            // Tarama animasyonu görülebilsin diye kısa bir alt süre tanınır.
            var pause = Task.Delay(450);
            result = await _predictor.PredictAsync(path);
            await pause;
        }
        finally
        {
            picturePreview.Scanning = false;
        }

        _lastPrediction = result;

        resultCard.ShowResult(LabelNames.Display(result.PredictedLabel), result.Confidence, result.IsUncertain, result.DominantColor);
        labelImageInfo.Text += $"   Tahmin süresi: {result.ElapsedMilliseconds:F0} ms";
        buttonTeachUnknown.Visible = result.IsUncertain;
        buttonExportSingle.Enabled = true;
        AddHistory(path);
        chartPanel.SetValues(result.Probabilities);
    }

    private async void ButtonBatch_Click(object? sender, EventArgs e)
    {
        using var dialog = new FolderBrowserDialog
        {
            Description = "Toplu tahmin yapılacak klasörü seçin",
            UseDescriptionForTitle = true
        };

        if (dialog.ShowDialog(this) == DialogResult.OK)
        {
            await RunBusyAsync(() => ScanFolderAsync(dialog.SelectedPath));
        }
    }

    private async Task ScanFolderAsync(string directory)
    {
        var files = BatchPredictionService.FindImages(directory);
        if (files.Count == 0)
        {
            ShowWarning("Seçilen klasörde JPG, JPEG, PNG veya BMP dosyası yok.");
            return;
        }

        ClearBatch();
        progressBar.Maximum = files.Count;
        _batchCancellation = new CancellationTokenSource();
        var token = _batchCancellation.Token;
        UpdateControls();

        // Progress<T> bildirimleri arayüz iş parçacığında çalışır.
        var progress = new Progress<BatchItem>(item =>
        {
            if (token.IsCancellationRequested || IsDisposed)
            {
                item.Thumbnail.Dispose();
                return;
            }

            AddBatchRow(item);
        });

        try
        {
            await _batch.ScanAsync(files, progress, token);
            AppendLog($"Toplu tarama tamamlandı: {files.Count} dosya.");
        }
        catch (OperationCanceledException)
        {
            AppendLog("Toplu tarama iptal edildi.");
        }
        finally
        {
            _batchCancellation.Dispose();
            _batchCancellation = null;
        }
    }

    private void AddBatchRow(BatchItem item)
    {
        var summary = item.Summary;
        _batchResults.Add(summary);

        var index = gridResults.Rows.Add(
            item.Thumbnail,
            summary.FileName,
            summary.IsSuccess ? LabelNames.Display(summary.PredictedLabel) : "HATA",
            summary.IsSuccess ? $"%{summary.Confidence * 100:F1}" : "-");

        var row = gridResults.Rows[index];
        if (!summary.IsSuccess)
        {
            row.DefaultCellStyle.ForeColor = Theme.Danger;
            row.Cells[columnFile.Index].ToolTipText = summary.ErrorMessage;
        }
        else if (summary.IsUncertain)
        {
            row.DefaultCellStyle.ForeColor = Theme.Warning;
            row.Cells[columnConfidence.Index].ToolTipText = "Düşük Güven / Kararsız Tahmin";
        }

        progressBar.Value = Math.Min(item.Index, progressBar.Maximum);
    }

    /// <summary>Satıra çift tıklanınca resim Tanı sayfasında büyük olarak açılır.</summary>
    private async void GridResults_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex >= 0 && e.RowIndex < _batchResults.Count)
        {
            var path = _batchResults[e.RowIndex].FilePath;
            await RunBusyAsync(() => ShowAndPredictAsync(path));
        }
    }

    private void GridResults_Paint(object? sender, PaintEventArgs e)
    {
        if (gridResults.Rows.Count == 0)
        {
            TextRenderer.DrawText(e.Graphics, "Bir klasör seçin, içindeki resimlerin hepsini birden tanıyayım.\nSonuçta bir satıra çift tıklayınca resim büyük açılır.",
                Font, gridResults.ClientRectangle, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private void ButtonCancel_Click(object? sender, EventArgs e) => _batchCancellation?.Cancel();

    private void ButtonExportSingle_Click(object? sender, EventArgs e)
    {
        if (_lastPrediction is not null)
        {
            Export(new[] { _lastPrediction }, "tahmin_raporu");
        }
    }

    private void ButtonExportBatch_Click(object? sender, EventArgs e) => Export(_batchResults, "toplu_tahmin_raporu");

    private void Export(IReadOnlyList<PredictionSummary> results, string baseName)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "CSV raporu|*.csv|JSON raporu|*.json",
            FileName = $"{baseName}_{DateTime.Now:yyyyMMdd_HHmmss}"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        try
        {
            _exporter.Export(results, dialog.FileName);
            AppendLog("Rapor kaydedildi: " + dialog.FileName);
        }
        catch (ImageClassifierException ex)
        {
            ShowWarning(ex.Message);
        }
    }

    private async Task ReloadModelAsync()
    {
        await _predictor.LoadModelAsync(AppPaths.ModelFile);
        header.Status = DescribeModel();
    }

    private string DescribeModel()
    {
        var text = $"Model hazır ({_predictor.Labels.Count} sınıf)";
        if (ReadMetadata() is { } metadata)
        {
            var details = $"Doğrulama başarımı  •  MicroAccuracy: %{metadata.MicroAccuracy * 100:F1}  •  MacroAccuracy: %{metadata.MacroAccuracy * 100:F1}";
            text += $"  •  Başarı: %{metadata.MicroAccuracy * 100:F0}";
            labelMetrics.Text = details;
            toolTip.SetToolTip(header, details);
        }

        return text;
    }

    private void ReportTraining(string message)
    {
        // Her görüntü için gelen ara satırlar kayıt kutusunu doldurmasın.
        if (!message.StartsWith("Phase: Bottleneck", StringComparison.Ordinal))
        {
            AppendLog(message);
        }

        // Ham eğitim satırları yerine kısa bir açıklama gösterilir.
        overlay.Detail = message.StartsWith("Phase: Training", StringComparison.Ordinal) ? "Model öğreniyor..."
            : message.StartsWith("Phase: Bottleneck", StringComparison.Ordinal) ? "Görüntülerin özellikleri çıkarılıyor..."
            : message;
    }

    // En son tahmin edilen 8 resim küçük şerit olarak tutulur.
    private void AddHistory(string path)
    {
        foreach (var old in flowHistory.Controls.OfType<PictureBox>().Where(p => (string?)p.Tag == path).ToList())
        {
            RemoveHistory(old);
        }

        using var image = ImageFileLoader.Load(path);
        var thumbnail = new PictureBox
        {
            Size = new Size(flowHistory.Height - 8, flowHistory.Height - 8),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = new Bitmap(image.Bitmap, 96, 96),
            BackColor = Theme.SurfaceDeep,
            Cursor = Cursors.Hand,
            Tag = path
        };
        thumbnail.Click += async (_, _) => await RunBusyAsync(() => ShowAndPredictAsync(path));
        toolTip.SetToolTip(thumbnail, Path.GetFileName(path));
        flowHistory.Controls.Add(thumbnail);
        flowHistory.Controls.SetChildIndex(thumbnail, 0);

        while (flowHistory.Controls.Count > 8)
        {
            RemoveHistory((PictureBox)flowHistory.Controls[^1]);
        }
    }

    private void RemoveHistory(PictureBox thumbnail)
    {
        flowHistory.Controls.Remove(thumbnail);
        thumbnail.Image?.Dispose();
        thumbnail.Dispose();
    }

    private async void ButtonTeachUnknown_Click(object? sender, EventArgs e) =>
        await TeachAsync(_lastPrediction is { } last ? new[] { last.FilePath } : Array.Empty<string>());

    /// <summary>İşlem sırasında düğmeleri kapatır ve hataları Türkçe iletiyle gösterir.</summary>
    private async Task RunBusyAsync(Func<Task> action)
    {
        if (_busy)
        {
            return;
        }

        _busy = true;
        UpdateControls();
        try
        {
            await action();
        }
        catch (ImageClassifierException ex)
        {
            AppendLog("Uyarı: " + ex.Message);
            ShowWarning(ex.Message);
        }
        catch (Exception ex)
        {
            AppendLog("Hata: " + ex);
            ShowWarning("Beklenmeyen bir hata oluştu:\n" + ex.Message);
        }
        finally
        {
            _busy = false;
            if (!IsDisposed)
            {
                UpdateControls();
            }
        }
    }

    private void UpdateControls()
    {
        buttonTeach.Enabled = !_busy;
        buttonTeachUnknown.Enabled = !_busy;
        buttonDemo.Enabled = !_busy;
        buttonDataset.Enabled = !_busy;
        buttonTrain.Enabled = !_busy;
        buttonOpenImage.Enabled = !_busy;
        buttonPaste.Enabled = !_busy;
        buttonClasses.Enabled = !_busy && _predictor.IsModelLoaded;
        buttonBatch.Enabled = !_busy;
        buttonCancel.Enabled = _batchCancellation is not null;
        buttonExportSingle.Enabled = !_busy && _lastPrediction is not null;
        buttonExportBatch.Enabled = !_busy && _batchResults.Count > 0;
    }

    private void ClearPrediction()
    {
        _lastPrediction = null;
        picturePreview.Image?.Dispose();
        picturePreview.Image = null;
        resultCard.Reset();
        buttonTeachUnknown.Visible = false;
        labelImageInfo.Text = "Bir görüntü seçin, sürükleyip bırakın veya Ctrl+V ile yapıştırın.";
        chartPanel.SetValues(Array.Empty<ClassProbability>());
    }

    private void ClearBatch()
    {
        foreach (DataGridViewRow row in gridResults.Rows)
        {
            (row.Cells[columnThumbnail.Index].Value as Image)?.Dispose();
        }

        gridResults.Rows.Clear();
        _batchResults.Clear();
        progressBar.Value = 0;
    }

    private void AppendLog(string message)
    {
        if (!IsDisposed)
        {
            textLog.AppendText($"[{DateTime.Now:HH:mm:ss}] {message.ReplaceLineEndings(" ")}{Environment.NewLine}");
        }
    }

    /// <summary>Ctrl+V ile panodaki görüntü tahmin edilir.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == (Keys.Control | Keys.V))
        {
            _ = RunBusyAsync(PasteImageAsync);
            return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    private async void ButtonPaste_Click(object? sender, EventArgs e) => await RunBusyAsync(PasteImageAsync);

    private async Task PasteImageAsync()
    {
        var files = ClipboardImages.Read();
        if (files.Count == 0)
        {
            throw new ImageClassifierException("Panoda yapıştırılacak bir görüntü yok.");
        }

        await ShowAndPredictAsync(files[0]);
    }

    private void ButtonClasses_Click(object? sender, EventArgs e)
    {
        var samples = ReadMetadata()?.SamplesPerCategory ?? new Dictionary<string, int>();
        using var dialog = new CategoryListForm(_predictor.Labels, samples);
        dialog.ShowDialog(this);
    }

    private void CheckShowAll_CheckedChanged(object? sender, EventArgs e) => chartPanel.ShowAll = checkShowAll.Checked;

    private ModelMetadata? ReadMetadata()
    {
        try
        {
            return File.Exists(AppPaths.MetadataFile)
                ? JsonSerializer.Deserialize<ModelMetadata>(File.ReadAllText(AppPaths.MetadataFile))
                : null;
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            AppendLog("model_metadata.json okunamadı: " + ex.Message);
            return null;
        }
    }

    private void ShowWarning(string message) =>
        MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static string FormatSize(long bytes) =>
        bytes < 1024 * 1024 ? $"{bytes / 1024.0:F1} KB" : $"{bytes / (1024.0 * 1024):F2} MB";
}
