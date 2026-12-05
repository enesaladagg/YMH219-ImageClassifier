using System.ComponentModel;

namespace ImageClassifier.UI;

/// <summary>Modelin tanıdığı sınıfları ve eğitimdeki görüntü sayılarını listeler.</summary>
[DesignerCategory("Code")]
internal sealed class CategoryListForm : Form
{
    public CategoryListForm(IReadOnlyList<string> labels, IReadOnlyDictionary<string, int> samples)
    {
        Text = $"Tanınan Sınıflar ({labels.Count})";
        BackColor = Theme.Surface;
        TitleBar.Apply(this);
        Font = new Font("Segoe UI", 9F);
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(360, 480);
        StartPosition = FormStartPosition.CenterParent;
        MinimizeBox = false;
        ShowInTaskbar = false;
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                Close();
            }
        };

        var list = new ListView
        {
            Dock = DockStyle.Fill,
            View = View.Details,
            FullRowSelect = true,
            BorderStyle = BorderStyle.None,
            HeaderStyle = ColumnHeaderStyle.Nonclickable,
            BackColor = Theme.Surface,
            ForeColor = Theme.Text
        };
        list.Columns.Add("Sınıf");
        list.Columns.Add("Görüntü sayısı", -2, HorizontalAlignment.Right);

        foreach (var label in labels.OrderBy(LabelNames.Display, StringComparer.CurrentCulture))
        {
            var count = samples.TryGetValue(label, out var value) ? value.ToString() : "-";
            list.Items.Add(new ListViewItem(new[] { LabelNames.Display(label), count }));
        }

        list.Resize += (_, _) => ResizeColumns(list);
        Controls.Add(list);
        Shown += (_, _) => ResizeColumns(list);
    }

    private static void ResizeColumns(ListView list)
    {
        list.Columns[0].Width = (int)(list.ClientSize.Width * 0.62);
        list.Columns[1].Width = list.ClientSize.Width - list.Columns[0].Width;
    }
}
