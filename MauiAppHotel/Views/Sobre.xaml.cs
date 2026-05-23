using MauiAppHotel.Models;
using MauiAppHotel.Views;

namespace MauiAppHotel.Views;
public partial class Sobre : ContentPage
{
    public Sobre()
    {
        InitializeComponent();
    }

    private void Voltar_Clicked(object sender, EventArgs e)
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
    private async void BtnVoltar2_Pressed(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnVoltar2.ScaleTo(0.95, 80),
            BtnVoltar2.FadeTo(0.8, 80)
        );
    }

    private async void BtnVoltar2_Released(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnVoltar2.ScaleTo(1, 80),
            BtnVoltar2.FadeTo(1, 80)
        );
    }
}