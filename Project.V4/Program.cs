namespace Tyuiu.YuschenkovDP.Sprint7.Project.V4;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new FormLibrary_YDP());
    }
}
