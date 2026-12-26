namespace CleanHouse.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Buổi 4: Đăng nhập -> FormMainShell (sidebar + RBAC).
            // Đăng xuất trong Shell trả DialogResult.Retry để quay lại FormLogin,
            // đóng Shell bằng nút X thì thoát ứng dụng.
            while (true)
            {
                using var loginForm = new FormLogin();
                if (loginForm.ShowDialog() != DialogResult.OK)
                    break;

                using var mainShell = new FormMainShell();
                if (mainShell.ShowDialog() != DialogResult.Retry)
                    break;
            }
        }
    }
}
