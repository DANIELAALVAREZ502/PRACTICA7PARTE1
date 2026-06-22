namespace Ejercicio4PRACT7_6439050;

public partial class PaginaUno : ContentPage
{
	public PaginaUno()
	{
		InitializeComponent();
	}

	private void Button_Clicked(object sender, EventArgs e)
	{
		Navigation.PushAsync(new PaginaDos());
	}
}