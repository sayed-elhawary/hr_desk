using HRSystem.Data;

namespace HRSystem;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        Database.Initialize();

        Application.Run(new Forms.LoginForm());
    }
}