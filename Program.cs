using System.Globalization;
using GymManagementSystem.Data;
using GymManagementSystem.Forms;

namespace GymManagementSystem
{
    internal static class Program
    {
        //COM is Microsoft’s Windows component standard;
        //WinForms needs [STAThread] so UI threads stay compatible with COM-backed Windows dialogs and
        //clipboard features.
        [STAThread]
        static void Main()
        {
            // Keep date pickers, currency formatting, and dialogs consistently in English
            var englishCulture = CultureInfo.GetCultureInfo("en-US");
            CultureInfo.DefaultThreadCurrentCulture = englishCulture;
            CultureInfo.DefaultThreadCurrentUICulture = englishCulture;
            // Applying WinForms project settings (visual styles, DPI scaling, default font) before creating UI
            ApplicationConfiguration.Initialize();
            // Creating tables and seeding demo data once before opening the UI
            try
            {
                DatabaseHelper.InitializeDatabase();
            }
            catch (Exception ex)
            {
                // Showing a safe startup error and stoping before launching WelcomeForm
                MessageBox.Show(
                    $"Failed to initialize the database:\n{ex.Message}",
                    "Database Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new WelcomeForm());
        }
    }
}
