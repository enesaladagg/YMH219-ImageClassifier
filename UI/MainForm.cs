using System.Text.Json;
using ImageClassifier.Interfaces;
using ImageClassifier.Models;
using ImageClassifier.Services;

namespace ImageClassifier.UI;

/// <summary>Ana pencere. İş mantığı servislerde, burada yalnızca arayüz akışı vardır.</summary>
public partial class MainForm : Form
{
    private readonly IModelTrainerService _trainer;
    private readonly IImagePredictionService _predictor;
    private readonly SyntheticDatasetGenerator _generator = new();
    private readonly BatchPredictionService _batch;
    private readonly ReportExporterService _exporter = new();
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
    }

    private async void MainForm_Load(object? sender, EventArgs e)
    {
        // Sol panel en geniş düğmeden dar olamaz (DPI ölçeğine göre hesaplanır).
        var leftMinimum = buttonDemo.Width + 2 * buttonDemo.Margin.Horizontal + layoutLeft.Padding.Horizontal;
        splitMain.SplitterDistance = Math.Max(leftMinimum, (int)(splitMain.Width * 0.46));
        splitMain.Panel1MinSize = leftMinimum;
        splitRight.SplitterDistance = (int)(splitRight.Height * 0.36);
        UpdateControls();

        if (File.Exists(AppPaths.ModelFile))
        {
            await RunBusyAsync(ReloadModelAsync);
        }
        else
        {
            labelModelStatus.Text = "Model yok. Veri seti oluşturup \"Modeli Eğit\" düğmesine basın.";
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

    private async void ButtonTrain_Click(object? sender, EventArgs e) => await RunBusyAsync(async () =>
    {
        progressBar.Style = ProgressBarStyle.Marquee;
        labelModelStatus.Text = "Model eğitiliyor...";
        try
        {
            await _trainer.TrainAsync(_datasetDirectory, AppPaths.ModelFile, new Progress<string>(AppendLog));
        }
        finally
        {
            progressBar.Style = ProgressBarStyle.Blocks;
            // Eğitim başarısız olsa da önceki model kullanımda kalır.
            labelModelStatus.Text = _predictor.IsModelLoaded ? DescribeModel() : "Model yok.";
        }

        await ReloadModelAsync();

        // Eski modelle üretilen sonuçlar artık geçerli değil.
        ClearPrediction();
        ClearBatch();
    });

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
        ClearPrediction();

        using (var image = ImageFileLoader.Load(path))
        {
            picturePreview.Image = new Bitmap(image.Bitmap);
            labelImageInfo.Text = $"{Path.GetFileName(path)}\n" +
                                  $"Çözünürlük: {image.Bitmap.Width} x {image.Bitmap.Height}   " +
                                  $"Boyut: {FormatSize(image.FileSizeBytes)}   Biçim: {image.Format}";
        }

        var result = await _predictor.PredictAsync(path);
        _lastPrediction = result;

        labelPrediction.Text = $"{result.PredictedLabel}  —  % Güven: {result.Confidence * 100:F1}";
        labelWarning.Visible = result.IsUncertain;
        labelImageInfo.Text += $"   Tahmin süresi: {result.ElapsedMilliseconds:F0} ms\nBaskın renk: {result.DominantColor}";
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
            summary.IsSuccess ? summary.PredictedLabel : "HATA",
            summary.IsSuccess ? $"%{summary.Confidence * 100:F1}" : "-");

        var row = gridResults.Rows[index];
        if (!summary.IsSuccess)
        {
            row.DefaultCellStyle.ForeColor = Color.Salmon;
            row.Cells[columnFile.Index].ToolTipText = summary.ErrorMessage;
        }
        else if (summary.IsUncertain)
        {
            row.DefaultCellStyle.ForeColor = Theme.Warning;
            row.Cells[columnConfidence.Index].ToolTipText = "Düşük Güven / Kararsız Tahmin";
        }

        progressBar.Value = Math.Min(item.Index, progressBar.Maximum);
    }

    private void GridResults_SelectionChanged(object? sender, EventArgs e)
    {
        var index = gridResults.CurrentRow?.Index ?? -1;
        if (index >= 0 && index < _batchResults.Count && gridResults.Focused)
        {
            chartPanel.SetValues(_batchResults[index].Probabilities);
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
        labelModelStatus.Text = DescribeModel();
    }

    private string DescribeModel()
    {
        var text = $"Model hazır ({_predictor.Labels.Count} sınıf)";
        try
        {
            if (File.Exists(AppPaths.MetadataFile) &&
                JsonSerializer.Deserialize<ModelMetadata>(File.ReadAllText(AppPaths.MetadataFile)) is { } metadata)
            {
                text += $"  •  Micro: %{metadata.MicroAccuracy * 100:F1}  •  Macro: %{metadata.MacroAccuracy * 100:F1}";
            }
        }
        catch (Exception ex) when (ex is IOException or JsonException or UnauthorizedAccessException)
        {
            AppendLog("model_metadata.json okunamadı: " + ex.Message);
        }

        return text;
    }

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
        buttonDemo.Enabled = !_busy;
        buttonDataset.Enabled = !_busy;
        buttonTrain.Enabled = !_busy;
        buttonOpenImage.Enabled = !_busy;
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
        labelPrediction.Text = "Tahmin: -";
        labelWarning.Visible = false;
        labelImageInfo.Text = "Bir görüntü seçin veya önizleme alanına sürükleyip bırakın.";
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

    // Düz düğmelerin pasif yazısı koyu zeminde okunmadığı için yeniden çizilir.
    private static void PaintDisabledButton(object? sender, PaintEventArgs e)
    {
        if (sender is Button { Enabled: false } button)
        {
            var area = Rectangle.Inflate(button.ClientRectangle, -2, -2);
            using var brush = new SolidBrush(Theme.Surface);
            e.Graphics.FillRectangle(brush, area);
            TextRenderer.DrawText(e.Graphics, button.Text, button.Font, area, Theme.Muted,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }

    private void ShowWarning(string message) =>
        MessageBox.Show(this, message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);

    private static string FormatSize(long bytes) =>
        bytes < 1024 * 1024 ? $"{bytes / 1024.0:F1} KB" : $"{bytes / (1024.0 * 1024):F2} MB";
}
