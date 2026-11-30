using PRG_MAUI_Car_Register.ViewModel;

namespace PRG_MAUI_Car_Register
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            BindingContext = MainPageViewModel.Instance;
        }
    }
}
