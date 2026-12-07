using QuanLyHomeStay.Forms;

namespace QuanLyHomeStay;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using var login = new FrmLogin();
            if (login.ShowDialog() != DialogResult.OK)
                break;

            using var main = new FrmMain();
            Application.Run(main);

            if (!main.LogoutRequested)
                break;
        }
    }
}
