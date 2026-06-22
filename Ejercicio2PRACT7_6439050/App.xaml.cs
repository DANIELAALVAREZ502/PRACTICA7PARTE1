using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio2PRACT7_6439050
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ContentPageDemostracion();
        }
    }
}