using System.Globalization;
using Gr8FoodManagementSystem.Data;
using Gr8FoodManagementSystem.Forms;
using Gr8FoodManagementSystem.Utilities;

namespace Gr8FoodManagementSystem;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        var usCulture = CultureInfo.GetCultureInfo("en-US");
        CultureInfo.DefaultThreadCurrentCulture = usCulture;
        CultureInfo.DefaultThreadCurrentUICulture = usCulture;

        ApplicationConfiguration.Initialize();

        try
        {
            DatabaseInitializer.InitializeDatabase();
            AppServices.Initialize();
            Application.Run(new LoginForm());
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                $"Application startup failed.\n\n{exception.Message}",
                "Gr8Food Management System",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}
