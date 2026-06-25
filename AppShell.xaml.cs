namespace SmartPillBox;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Daftarkan semua route yang dipakai GoToAsync
        Routing.RegisterRoute("register",       typeof(Pages.RegisterPage));
        Routing.RegisterRoute("verification",   typeof(Pages.VerificationPage));
        Routing.RegisterRoute("dashboard",      typeof(Pages.PatientDashboardPage));
        Routing.RegisterRoute("admindashboard", typeof(Pages.AdminDashboardPage));
        Routing.RegisterRoute("dbviewer",       typeof(Pages.DatabaseViewerPage));  // BARU
    }
}
