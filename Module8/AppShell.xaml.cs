namespace Module8
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute("ProfilePage", typeof(ProfilePage));
        }
    }
}
