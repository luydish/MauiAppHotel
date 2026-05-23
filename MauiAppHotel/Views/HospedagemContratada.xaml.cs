namespace MauiAppHotel.Views;

public partial class HospedagemContratada : ContentPage
{
	public HospedagemContratada()
	{
		InitializeComponent();
	}

    private void Button_Clicked(object sender, EventArgs e)
    {
		try
		{
			Navigation.PopAsync();
		}
		catch (Exception ex)
		{
			DisplayAlert("Ops", ex.Message, "Ok");
		}
    }
    private async void BtnVoltar_Pressed(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnVoltar.ScaleTo(0.95, 80),
            BtnVoltar.FadeTo(0.8, 80)
        );
    }

    private async void BtnVoltar_Released(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnVoltar.ScaleTo(1, 80),
            BtnVoltar.FadeTo(1, 80)
        );
    }
    private async void Sobre_Clicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new Sobre());
    }
    private async void BtnSob_Pressed(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnSob.ScaleTo(0.95, 80),
            BtnSob.FadeTo(0.8, 80)
        );
    }

    private async void BtnSob_Released(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnSob.ScaleTo(1, 80),
            BtnSob.FadeTo(1, 80)
        );
    }
}

