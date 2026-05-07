using DMera_Examen.Views;

namespace DMera_Examen;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        MainPage = new NavigationPage(new Login());
    }
}