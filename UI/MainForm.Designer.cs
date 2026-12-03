namespace ImageClassifier.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    private SplitContainer splitMain;
    private SplitContainer splitRight;
    private TableLayoutPanel layoutLeft;
    private TableLayoutPanel layoutBatch;
    private FlowLayoutPanel flowTraining;
    private FlowLayoutPanel flowImage;
    private FlowLayoutPanel flowBatch;
    private Button buttonDemo;
    private Button buttonDataset;
    private Button buttonTrain;
    private Button buttonOpenImage;
    private Button buttonExportSingle;
    private Button buttonBatch;
    private Button buttonCancel;
    private Button buttonExportBatch;
    private Label labelDataset;
    private Label labelModelStatus;
    private Label labelPrediction;
    private Label labelWarning;
    private Label labelImageInfo;
    private Label labelChartTitle;
    private TextBox textLog;
    private PictureBox picturePreview;
    private ConfidenceChartPanel chartPanel;
    private ProgressBar progressBar;
    private DataGridView gridResults;
    private DataGridViewImageColumn columnThumbnail;
    private DataGridViewTextBoxColumn columnFile;
    private DataGridViewTextBoxColumn columnLabel;
    private DataGridViewTextBoxColumn columnConfidence;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        splitMain = new SplitContainer();
        splitRight = new SplitContainer();
        layoutLeft = new TableLayoutPanel();
        layoutBatch = new TableLayoutPanel();
        flowTraining = new FlowLayoutPanel();
        flowImage = new FlowLayoutPanel();
        flowBatch = new FlowLayoutPanel();
        buttonDemo = new Button();
        buttonDataset = new Button();
        buttonTrain = new Button();
        buttonOpenImage = new Button();
        buttonExportSingle = new Button();
        buttonBatch = new Button();
        buttonCancel = new Button();
        buttonExportBatch = new Button();
        labelDataset = new Label();
        labelModelStatus = new Label();
        labelPrediction = new Label();
        labelWarning = new Label();
        labelImageInfo = new Label();
        labelChartTitle = new Label();
        textLog = new TextBox();
        picturePreview = new PictureBox();
        chartPanel = new ConfidenceChartPanel();
        progressBar = new ProgressBar();
        gridResults = new DataGridView();
        columnThumbnail = new DataGridViewImageColumn();
        columnFile = new DataGridViewTextBoxColumn();
        columnLabel = new DataGridViewTextBoxColumn();
        columnConfidence = new DataGridViewTextBoxColumn();
        ((System.ComponentModel.ISupportInitialize)splitMain).BeginInit();
        splitMain.Panel1.SuspendLayout();
        splitMain.Panel2.SuspendLayout();
        splitMain.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)splitRight).BeginInit();
        splitRight.Panel1.SuspendLayout();
        splitRight.Panel2.SuspendLayout();
        splitRight.SuspendLayout();
        layoutLeft.SuspendLayout();
        layoutBatch.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picturePreview).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();

        // splitMain
        splitMain.Dock = DockStyle.Fill;
        splitMain.Size = new Size(1200, 760);
        splitMain.SplitterDistance = 550;
        splitMain.SplitterWidth = 6;
        splitMain.Panel1.Controls.Add(layoutLeft);
        splitMain.Panel2.Controls.Add(splitRight);

        // splitRight
        splitRight.Dock = DockStyle.Fill;
        splitRight.Orientation = Orientation.Horizontal;
        splitRight.Size = new Size(644, 760);
        splitRight.SplitterDistance = 270;
        splitRight.SplitterWidth = 6;
        splitRight.Panel1.Controls.Add(chartPanel);
        splitRight.Panel1.Controls.Add(labelChartTitle);
        splitRight.Panel2.Controls.Add(layoutBatch);

        // layoutLeft
        layoutLeft.ColumnCount = 1;
        layoutLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutLeft.Dock = DockStyle.Fill;
        layoutLeft.Padding = new Padding(8);
        layoutLeft.RowCount = 9;
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutLeft.Controls.Add(flowTraining, 0, 0);
        layoutLeft.Controls.Add(labelDataset, 0, 1);
        layoutLeft.Controls.Add(labelModelStatus, 0, 2);
        layoutLeft.Controls.Add(textLog, 0, 3);
        layoutLeft.Controls.Add(flowImage, 0, 4);
        layoutLeft.Controls.Add(picturePreview, 0, 5);
        layoutLeft.Controls.Add(labelPrediction, 0, 6);
        layoutLeft.Controls.Add(labelWarning, 0, 7);
        layoutLeft.Controls.Add(labelImageInfo, 0, 8);

        // flowTraining
        flowTraining.AutoSize = true;
        flowTraining.Dock = DockStyle.Fill;
        flowTraining.Controls.Add(buttonDemo);
        flowTraining.Controls.Add(buttonDataset);
        flowTraining.Controls.Add(buttonTrain);

        // flowImage
        flowImage.AutoSize = true;
        flowImage.Dock = DockStyle.Fill;
        flowImage.Controls.Add(buttonOpenImage);
        flowImage.Controls.Add(buttonExportSingle);

        // düğmeler
        buttonDemo.AutoSize = true;
        buttonDemo.Padding = new Padding(6, 3, 6, 3);
        buttonDemo.Text = "Hazır Demo Veri Seti Oluştur (4 Kategori)";
        buttonDemo.Click += ButtonDemo_Click;

        buttonDataset.AutoSize = true;
        buttonDataset.Padding = new Padding(6, 3, 6, 3);
        buttonDataset.Text = "Veri Seti Klasörü Seç...";
        buttonDataset.Click += ButtonDataset_Click;

        buttonTrain.AutoSize = true;
        buttonTrain.Padding = new Padding(6, 3, 6, 3);
        buttonTrain.Text = "Modeli Eğit";
        buttonTrain.Click += ButtonTrain_Click;

        buttonOpenImage.AutoSize = true;
        buttonOpenImage.Padding = new Padding(6, 3, 6, 3);
        buttonOpenImage.Text = "Resim Seç...";
        buttonOpenImage.Click += ButtonOpenImage_Click;

        buttonExportSingle.AutoSize = true;
        buttonExportSingle.Padding = new Padding(6, 3, 6, 3);
        buttonExportSingle.Text = "Sonucu Dışa Aktar...";
        buttonExportSingle.Click += ButtonExportSingle_Click;

        buttonBatch.AutoSize = true;
        buttonBatch.Padding = new Padding(6, 3, 6, 3);
        buttonBatch.Text = "Klasör Tara...";
        buttonBatch.Click += ButtonBatch_Click;

        buttonCancel.AutoSize = true;
        buttonCancel.Padding = new Padding(6, 3, 6, 3);
        buttonCancel.Text = "İptal";
        buttonCancel.Click += ButtonCancel_Click;

        buttonExportBatch.AutoSize = true;
        buttonExportBatch.Padding = new Padding(6, 3, 6, 3);
        buttonExportBatch.Text = "Tabloyu Dışa Aktar...";
        buttonExportBatch.Click += ButtonExportBatch_Click;

        // etiketler
        labelDataset.AutoEllipsis = true;
        labelDataset.Dock = DockStyle.Fill;
        labelDataset.Height = 22;

        labelModelStatus.AutoSize = true;
        labelModelStatus.Dock = DockStyle.Fill;
        labelModelStatus.Font = new Font("Segoe UI Semibold", 9.5F);
        labelModelStatus.Padding = new Padding(0, 2, 0, 4);
        labelModelStatus.Text = "Model yükleniyor...";

        labelPrediction.AutoSize = true;
        labelPrediction.Dock = DockStyle.Fill;
        labelPrediction.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        labelPrediction.Padding = new Padding(0, 6, 0, 2);
        labelPrediction.Text = "Tahmin: -";

        labelWarning.AutoSize = true;
        labelWarning.Padding = new Padding(8, 4, 8, 4);
        labelWarning.Text = "⚠ Düşük Güven / Kararsız Tahmin";
        labelWarning.Visible = false;

        labelImageInfo.AutoSize = true;
        labelImageInfo.Dock = DockStyle.Fill;
        labelImageInfo.Padding = new Padding(0, 4, 0, 0);
        labelImageInfo.Text = "Bir görüntü seçin veya önizleme alanına sürükleyip bırakın.";

        labelChartTitle.Dock = DockStyle.Top;
        labelChartTitle.Font = new Font("Segoe UI Semibold", 10F);
        labelChartTitle.Height = 32;
        labelChartTitle.Text = "Tüm Sınıf Olasılıkları";
        labelChartTitle.TextAlign = ContentAlignment.MiddleLeft;

        // textLog
        textLog.Dock = DockStyle.Fill;
        textLog.Font = new Font("Consolas", 8.5F);
        textLog.Multiline = true;
        textLog.ReadOnly = true;
        textLog.ScrollBars = ScrollBars.Vertical;

        // picturePreview
        picturePreview.BorderStyle = BorderStyle.FixedSingle;
        picturePreview.Dock = DockStyle.Fill;
        picturePreview.SizeMode = PictureBoxSizeMode.Zoom;
        picturePreview.TabStop = false;

        // chartPanel
        chartPanel.Dock = DockStyle.Fill;

        // layoutBatch
        layoutBatch.ColumnCount = 1;
        layoutBatch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutBatch.Dock = DockStyle.Fill;
        layoutBatch.RowCount = 3;
        layoutBatch.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutBatch.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        layoutBatch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutBatch.Controls.Add(flowBatch, 0, 0);
        layoutBatch.Controls.Add(progressBar, 0, 1);
        layoutBatch.Controls.Add(gridResults, 0, 2);

        flowBatch.AutoSize = true;
        flowBatch.Dock = DockStyle.Fill;
        flowBatch.Controls.Add(buttonBatch);
        flowBatch.Controls.Add(buttonCancel);
        flowBatch.Controls.Add(buttonExportBatch);

        progressBar.Dock = DockStyle.Fill;

        // gridResults
        gridResults.AllowUserToAddRows = false;
        gridResults.AllowUserToDeleteRows = false;
        gridResults.AllowUserToResizeRows = false;
        gridResults.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        gridResults.BorderStyle = BorderStyle.None;
        gridResults.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        gridResults.Columns.AddRange(new DataGridViewColumn[] { columnThumbnail, columnFile, columnLabel, columnConfidence });
        gridResults.Dock = DockStyle.Fill;
        gridResults.MultiSelect = false;
        gridResults.ReadOnly = true;
        gridResults.RowHeadersVisible = false;
        gridResults.RowTemplate.Height = 52;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.SelectionChanged += GridResults_SelectionChanged;

        // Sıralama kapalı: satır sırası sonuç listesiyle eşleşmelidir.
        columnThumbnail.HeaderText = "Önizleme";
        columnThumbnail.FillWeight = 18F;
        columnThumbnail.ImageLayout = DataGridViewImageCellLayout.Zoom;
        columnFile.HeaderText = "Dosya Adı";
        columnFile.FillWeight = 42F;
        columnFile.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnLabel.HeaderText = "Tahmin";
        columnLabel.FillWeight = 24F;
        columnLabel.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnConfidence.HeaderText = "Güven";
        columnConfidence.FillWeight = 16F;
        columnConfidence.SortMode = DataGridViewColumnSortMode.NotSortable;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 760);
        Controls.Add(splitMain);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1040, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Görüntü Sınıflandırıcı (ML.NET)";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;
        ApplyTheme();

        splitMain.Panel1.ResumeLayout(false);
        splitMain.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitMain).EndInit();
        splitMain.ResumeLayout(false);
        splitRight.Panel1.ResumeLayout(false);
        splitRight.Panel2.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)splitRight).EndInit();
        splitRight.ResumeLayout(false);
        layoutLeft.ResumeLayout(false);
        layoutLeft.PerformLayout();
        layoutBatch.ResumeLayout(false);
        layoutBatch.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)picturePreview).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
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

    private void ApplyTheme()
    {
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        splitMain.BackColor = Theme.Border;
        splitRight.BackColor = Theme.Border;
        splitMain.Panel1.BackColor = Theme.Background;
        splitMain.Panel2.BackColor = Theme.Background;
        splitRight.Panel1.BackColor = Theme.Background;
        splitRight.Panel2.BackColor = Theme.Background;
        splitRight.Panel1.Padding = new Padding(8, 4, 8, 8);
        splitRight.Panel2.Padding = new Padding(8);

        foreach (var button in new[] { buttonDemo, buttonDataset, buttonTrain, buttonOpenImage,
                     buttonExportSingle, buttonBatch, buttonCancel, buttonExportBatch })
        {
            button.FlatStyle = FlatStyle.Flat;
            button.FlatAppearance.BorderColor = Theme.Border;
            button.BackColor = Theme.Control;
            button.ForeColor = Theme.Text;
            button.Paint += PaintDisabledButton;
        }

        buttonTrain.BackColor = Theme.Accent;
        buttonTrain.ForeColor = Color.White;
        labelDataset.ForeColor = Theme.Muted;
        labelImageInfo.ForeColor = Theme.Muted;
        labelWarning.BackColor = Theme.Warning;
        labelWarning.ForeColor = Color.Black;
        textLog.BackColor = Theme.Surface;
        textLog.ForeColor = Theme.Muted;
        textLog.BorderStyle = BorderStyle.FixedSingle;
        picturePreview.BackColor = Theme.Surface;

        gridResults.EnableHeadersVisualStyles = false;
        gridResults.BackgroundColor = Theme.Surface;
        gridResults.GridColor = Theme.Border;
        gridResults.DefaultCellStyle.BackColor = Theme.Surface;
        gridResults.DefaultCellStyle.ForeColor = Theme.Text;
        gridResults.DefaultCellStyle.SelectionBackColor = Theme.Control;
        gridResults.DefaultCellStyle.SelectionForeColor = Theme.Text;
        gridResults.ColumnHeadersDefaultCellStyle.BackColor = Theme.Control;
        gridResults.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
        gridResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Control;
    }
}
