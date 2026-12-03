using ImageClassifier.Services;
using ImageClassifier.UI;

namespace ImageClassifier;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Yakalanmayan arayüz hataları uygulamayı kapatmasın.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => MessageBox.Show(
            "Beklenmeyen bir hata oluştu:\n" + e.Exception.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);

        using var predictor = new ImagePredictionService();
        Application.Run(new MainForm(new ModelTrainerService(), predictor));
    }
}
