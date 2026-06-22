using Microsoft.Extensions.DependencyInjection;

namespace Ejercicio4PRACT7_6439050
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
            //inicializamos la paginaUno como pagina de navegacion
            MainPage = new NavigationPage(new PaginaUno());
        }
    }
}