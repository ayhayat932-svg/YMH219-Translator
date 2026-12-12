namespace Translator;

static class Program
{
    /// <summary>
    ///  The main entry point for the application.
    /// </summary>
    [STAThread]
    static void Main()
    {
        // To customize application configuration such as set high DPI settings or default font,
        // see https://aka.ms/applicationconfiguration.
        ApplicationConfiguration.Initialize();

        // Yakalanmamış bir hata olursa uygulama çökmek yerine kullanıcıya mesaj gösterir.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) =>
            MessageBox.Show($"Beklenmeyen bir hata oluştu:\n{e.Exception.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);

        Application.Run(new AnaForm());
    }    
}