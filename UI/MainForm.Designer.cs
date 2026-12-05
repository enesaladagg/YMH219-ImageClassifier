using ImageClassifier.UI.Controls;

namespace ImageClassifier.UI;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;

    private HeaderBar header;
    private FlowLayoutPanel flowTabs;
    private NeonButton tabRecognize;
    private NeonButton tabBatch;
    private NeonButton tabTrain;
    private NeonButton buttonTheme;
    private Panel pageHost;
    private BusyOverlay overlay;
    private Toast toast;
    private ToolTip toolTip;

    private TableLayoutPanel pageRecognize;
    private TableLayoutPanel layoutImage;
    private TableLayoutPanel layoutResult;
    private FlowLayoutPanel flowImage;
    private FlowLayoutPanel flowHistory;
    private NeonButton buttonOpenImage;
    private NeonButton buttonPaste;
    private NeonButton buttonExportSingle;
    private NeonButton buttonTeachUnknown;
    private DropZoneBox picturePreview;
    private ResultCard resultCard;
    private Label labelImageInfo;
    private Label labelChartTitle;
    private ConfidenceChartPanel chartPanel;
    private ToggleSwitch checkShowAll;

    private TableLayoutPanel pageBatch;
    private FlowLayoutPanel flowBatch;
    private NeonButton buttonBatch;
    private NeonButton buttonCancel;
    private NeonButton buttonExportBatch;
    private GlowProgressBar progressBar;
    private DataGridView gridResults;
    private DataGridViewImageColumn columnThumbnail;
    private DataGridViewTextBoxColumn columnFile;
    private DataGridViewTextBoxColumn columnLabel;
    private DataGridViewTextBoxColumn columnConfidence;

    private TableLayoutPanel pageTrain;
    private FlowLayoutPanel flowTraining;
    private NeonButton buttonTeach;
    private NeonButton buttonTrain;
    private NeonButton buttonClasses;
    private NeonButton buttonDemo;
    private NeonButton buttonDataset;
    private Label labelTrainHelp;
    private Label labelDataset;
    private Label labelMetrics;
    private TextBox textLog;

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
        components = new System.ComponentModel.Container();
        toolTip = new ToolTip(components);
        header = new HeaderBar();
        flowTabs = new FlowLayoutPanel();
        tabRecognize = new NeonButton();
        tabBatch = new NeonButton();
        tabTrain = new NeonButton();
        buttonTheme = new NeonButton();
        pageHost = new Panel();
        overlay = new BusyOverlay();
        toast = new Toast();

        pageRecognize = new TableLayoutPanel();
        layoutImage = new TableLayoutPanel();
        layoutResult = new TableLayoutPanel();
        flowImage = new FlowLayoutPanel();
        flowHistory = new FlowLayoutPanel();
        buttonOpenImage = new NeonButton();
        buttonPaste = new NeonButton();
        buttonExportSingle = new NeonButton();
        buttonTeachUnknown = new NeonButton();
        picturePreview = new DropZoneBox();
        resultCard = new ResultCard();
        labelImageInfo = new Label();
        labelChartTitle = new Label();
        chartPanel = new ConfidenceChartPanel();
        checkShowAll = new ToggleSwitch();

        pageBatch = new TableLayoutPanel();
        flowBatch = new FlowLayoutPanel();
        buttonBatch = new NeonButton();
        buttonCancel = new NeonButton();
        buttonExportBatch = new NeonButton();
        progressBar = new GlowProgressBar();
        gridResults = new DataGridView();
        columnThumbnail = new DataGridViewImageColumn();
        columnFile = new DataGridViewTextBoxColumn();
        columnLabel = new DataGridViewTextBoxColumn();
        columnConfidence = new DataGridViewTextBoxColumn();

        pageTrain = new TableLayoutPanel();
        flowTraining = new FlowLayoutPanel();
        buttonTeach = new NeonButton();
        buttonTrain = new NeonButton();
        buttonClasses = new NeonButton();
        buttonDemo = new NeonButton();
        buttonDataset = new NeonButton();
        labelTrainHelp = new Label();
        labelDataset = new Label();
        labelMetrics = new Label();
        textLog = new TextBox();
        ((System.ComponentModel.ISupportInitialize)picturePreview).BeginInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).BeginInit();
        SuspendLayout();

        // Başlık ve sekmeler
        header.Dock = DockStyle.Top;
        header.Height = 56;

        flowTabs.Dock = DockStyle.Top;
        flowTabs.AutoSize = true;
        flowTabs.Padding = new Padding(10, 8, 10, 4);
        flowTabs.Controls.AddRange(new Control[] { tabRecognize, tabBatch, tabTrain, buttonTheme });
        SetButton(tabRecognize, "Tanı", "", (_, _) => ShowPage(pageRecognize));
        SetButton(tabBatch, "Toplu Tarama", "", (_, _) => ShowPage(pageBatch));
        SetButton(tabTrain, "Öğret ve Eğit", "", (_, _) => ShowPage(pageTrain));
        SetButton(buttonTheme, "Açık Mod", "", ButtonTheme_Click);
        buttonTheme.Margin = new Padding(24, 3, 3, 3);

        pageHost.Dock = DockStyle.Fill;
        pageHost.Padding = new Padding(10, 4, 10, 10);
        pageHost.Controls.AddRange(new Control[] { pageRecognize, pageBatch, pageTrain, overlay, toast });
        overlay.Dock = DockStyle.Fill;

        // Tanı sayfası
        pageRecognize.Dock = DockStyle.Fill;
        pageRecognize.ColumnCount = 2;
        pageRecognize.RowCount = 1;
        pageRecognize.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 57F));
        pageRecognize.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 43F));
        pageRecognize.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageRecognize.Controls.Add(layoutImage, 0, 0);
        pageRecognize.Controls.Add(layoutResult, 1, 0);

        layoutImage.Dock = DockStyle.Fill;
        layoutImage.Padding = new Padding(8);
        layoutImage.ColumnCount = 1;
        layoutImage.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutImage.RowCount = 3;
        layoutImage.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutImage.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutImage.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutImage.Controls.Add(flowImage, 0, 0);
        layoutImage.Controls.Add(picturePreview, 0, 1);
        layoutImage.Controls.Add(flowHistory, 0, 2);

        flowImage.AutoSize = true;
        flowImage.Dock = DockStyle.Fill;
        flowImage.Controls.AddRange(new Control[] { buttonOpenImage, buttonPaste, buttonExportSingle });
        SetButton(buttonOpenImage, "Resim Seç...", "", ButtonOpenImage_Click);
        buttonOpenImage.Primary = true;
        SetButton(buttonPaste, "Yapıştır (Ctrl+V)", "", ButtonPaste_Click);
        SetButton(buttonExportSingle, "Sonucu Dışa Aktar...", "", ButtonExportSingle_Click);

        picturePreview.Dock = DockStyle.Fill;
        picturePreview.TabStop = false;

        flowHistory.Dock = DockStyle.Fill;
        flowHistory.Height = 70;
        flowHistory.WrapContents = false;

        layoutResult.Dock = DockStyle.Fill;
        layoutResult.Padding = new Padding(10, 8, 10, 8);
        layoutResult.ColumnCount = 1;
        layoutResult.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        layoutResult.RowCount = 6;
        layoutResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutResult.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layoutResult.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        layoutResult.Controls.Add(resultCard, 0, 0);
        layoutResult.Controls.Add(buttonTeachUnknown, 0, 1);
        layoutResult.Controls.Add(labelImageInfo, 0, 2);
        layoutResult.Controls.Add(labelChartTitle, 0, 3);
        layoutResult.Controls.Add(chartPanel, 0, 4);
        layoutResult.Controls.Add(checkShowAll, 0, 5);

        resultCard.Dock = DockStyle.Fill;
        resultCard.Height = 96;

        SetButton(buttonTeachUnknown, "Tanımadım mı? Bunu bana öğret", "", ButtonTeachUnknown_Click);
        buttonTeachUnknown.Primary = true;
        buttonTeachUnknown.Dock = DockStyle.Fill;
        buttonTeachUnknown.Visible = false;

        labelImageInfo.AutoSize = true;
        labelImageInfo.Dock = DockStyle.Fill;
        labelImageInfo.Padding = new Padding(0, 6, 0, 6);
        labelImageInfo.Text = "Bir görüntü seçin, sürükleyip bırakın veya Ctrl+V ile yapıştırın.";

        labelChartTitle.AutoSize = true;
        labelChartTitle.Font = new Font("Segoe UI Semibold", 10.5F);
        labelChartTitle.Padding = new Padding(0, 6, 0, 6);
        labelChartTitle.Text = "Sınıf Olasılıkları";

        chartPanel.Dock = DockStyle.Fill;

        checkShowAll.AutoSize = true;
        checkShowAll.Text = "Tüm sınıfları göster";
        checkShowAll.CheckedChanged += CheckShowAll_CheckedChanged;

        // Toplu tarama sayfası
        pageBatch.Dock = DockStyle.Fill;
        pageBatch.Padding = new Padding(8);
        pageBatch.ColumnCount = 1;
        pageBatch.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageBatch.RowCount = 3;
        pageBatch.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageBatch.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageBatch.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageBatch.Controls.Add(flowBatch, 0, 0);
        pageBatch.Controls.Add(progressBar, 0, 1);
        pageBatch.Controls.Add(gridResults, 0, 2);

        flowBatch.AutoSize = true;
        flowBatch.Dock = DockStyle.Fill;
        flowBatch.Controls.AddRange(new Control[] { buttonBatch, buttonCancel, buttonExportBatch });
        SetButton(buttonBatch, "Klasör Tara...", "", ButtonBatch_Click);
        buttonBatch.Primary = true;
        SetButton(buttonCancel, "İptal", "", ButtonCancel_Click);
        SetButton(buttonExportBatch, "Tabloyu Dışa Aktar...", "", ButtonExportBatch_Click);

        progressBar.Dock = DockStyle.Fill;
        progressBar.Height = 18;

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
        gridResults.RowTemplate.Height = 56;
        gridResults.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        gridResults.CellDoubleClick += GridResults_CellDoubleClick;
        gridResults.Paint += GridResults_Paint;

        // Sıralama kapalı: satır sırası sonuç listesiyle eşleşmelidir.
        columnThumbnail.HeaderText = "Önizleme";
        columnThumbnail.FillWeight = 14F;
        columnThumbnail.ImageLayout = DataGridViewImageCellLayout.Zoom;
        columnFile.HeaderText = "Dosya Adı";
        columnFile.FillWeight = 46F;
        columnFile.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnLabel.HeaderText = "Tahmin";
        columnLabel.FillWeight = 24F;
        columnLabel.SortMode = DataGridViewColumnSortMode.NotSortable;
        columnConfidence.HeaderText = "Güven";
        columnConfidence.FillWeight = 16F;
        columnConfidence.SortMode = DataGridViewColumnSortMode.NotSortable;

        // Öğret ve eğit sayfası
        pageTrain.Dock = DockStyle.Fill;
        pageTrain.Padding = new Padding(14);
        pageTrain.ColumnCount = 1;
        pageTrain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        pageTrain.RowCount = 5;
        pageTrain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageTrain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageTrain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageTrain.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        pageTrain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        pageTrain.Controls.Add(labelTrainHelp, 0, 0);
        pageTrain.Controls.Add(flowTraining, 0, 1);
        pageTrain.Controls.Add(labelDataset, 0, 2);
        pageTrain.Controls.Add(labelMetrics, 0, 3);
        pageTrain.Controls.Add(textLog, 0, 4);

        labelTrainHelp.AutoSize = true;
        labelTrainHelp.Padding = new Padding(3, 0, 0, 8);
        labelTrainHelp.Text = "Yeni bir nesne tanıtmak için \"Nesne Öğret\" yeterli. Klasöre kendiniz resim eklediyseniz \"Modeli Eğit\" deyin.";

        flowTraining.AutoSize = true;
        flowTraining.Dock = DockStyle.Fill;
        flowTraining.Controls.AddRange(new Control[] { buttonTeach, buttonTrain, buttonClasses, buttonDataset, buttonDemo });
        SetButton(buttonTeach, "Nesne Öğret", "", ButtonTeach_Click);
        buttonTeach.Primary = true;
        SetButton(buttonTrain, "Modeli Eğit", "", ButtonTrain_Click);
        SetButton(buttonClasses, "Sınıflar...", "", ButtonClasses_Click);
        SetButton(buttonDataset, "Veri Seti Klasörü Seç...", "", ButtonDataset_Click);
        SetButton(buttonDemo, "Hazır Demo Veri Seti Oluştur (4 Kategori)", "", ButtonDemo_Click);

        labelDataset.AutoEllipsis = true;
        labelDataset.Dock = DockStyle.Fill;
        labelDataset.Height = 26;

        labelMetrics.AutoSize = true;
        labelMetrics.Padding = new Padding(3, 0, 0, 8);

        textLog.Dock = DockStyle.Fill;
        textLog.Font = new Font("Consolas", 9F);
        textLog.Multiline = true;
        textLog.ReadOnly = true;
        textLog.ScrollBars = ScrollBars.Vertical;

        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1200, 800);
        Controls.Add(pageHost);
        Controls.Add(flowTabs);
        Controls.Add(header);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(1040, 720);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "YMH219 - Görüntü Sınıflandırıcı (ML.NET)";
        Load += MainForm_Load;
        FormClosing += MainForm_FormClosing;
        ApplyTheme();

        ((System.ComponentModel.ISupportInitialize)picturePreview).EndInit();
        ((System.ComponentModel.ISupportInitialize)gridResults).EndInit();
        ResumeLayout(false);
        PerformLayout();
    }

    private static void SetButton(NeonButton button, string text, string glyph, EventHandler click)
    {
        button.AutoSize = true;
        button.Text = text;
        button.Glyph = glyph;
        button.Click += click;
    }

    private void ApplyTheme()
    {
        BackColor = Theme.Background;
        ForeColor = Theme.Text;
        flowTabs.BackColor = Theme.Background;
        pageHost.BackColor = Theme.Background;
        pageRecognize.BackColor = Theme.Background;
        layoutImage.BackColor = Theme.Surface;
        layoutResult.BackColor = Theme.Surface;
        pageBatch.BackColor = Theme.Surface;
        pageTrain.BackColor = Theme.Surface;

        labelDataset.ForeColor = Theme.Muted;
        labelImageInfo.ForeColor = Theme.Muted;
        labelTrainHelp.ForeColor = Theme.Muted;
        textLog.BackColor = Theme.SurfaceDeep;
        textLog.ForeColor = Theme.Muted;
        textLog.BorderStyle = BorderStyle.None;

        gridResults.EnableHeadersVisualStyles = false;
        gridResults.BackgroundColor = Theme.SurfaceDeep;
        gridResults.GridColor = Theme.Control;
        gridResults.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        gridResults.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        gridResults.DefaultCellStyle.BackColor = Theme.SurfaceDeep;
        gridResults.DefaultCellStyle.ForeColor = Theme.Text;
        gridResults.DefaultCellStyle.SelectionBackColor = Theme.Control;
        gridResults.DefaultCellStyle.SelectionForeColor = Theme.Cyan;
        gridResults.ColumnHeadersDefaultCellStyle.BackColor = Theme.Control;
        gridResults.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Text;
        gridResults.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.Control;

        chartPanel.BackColor = Theme.Surface;
        chartPanel.ForeColor = Theme.Text;
        picturePreview.BackColor = Theme.SurfaceDeep;
        buttonTheme.Text = Theme.IsLight ? "Koyu Mod" : "Açık Mod";
        buttonTheme.Glyph = Theme.IsLight ? "" : "";
        TitleBar.Apply(this);
    }
}
