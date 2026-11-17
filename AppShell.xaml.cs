namespace DigitDetective
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            // Start on auth (or game if you want)
            // Routing.RegisterRoute(...) is already done by ShellContent
        }

        public static async Task GoToAsync(string route)
            => await Current.GoToAsync($"//{route}");
    }
}
