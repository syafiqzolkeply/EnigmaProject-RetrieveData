namespace EnigmaProject
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            // Ensure the native SQLite (e_sqlite3) is wired up

            SQLitePCL.Batteries_V2.Init();

            ApplicationConfiguration.Initialize();
            Application.Run(new MainMenu());
        }
    }
}