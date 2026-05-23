using MauiAppHotel.Models;
using MauiAppHotel.Views;

namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagens : ContentPage
{
	App PropriedadesApp;


	public ContratacaoHospedagens()
	{
		InitializeComponent();
		PropriedadesApp = (App)Application.Current;
		pck_quarto.ItemsSource = PropriedadesApp.lista_de_quartos;
		dtpck_checkin.MinimumDate = DateTime.Now;
		dtpck_checkin.MaximumDate = new DateTime(DateTime.Now.Year, DateTime.Now.Month + 1, DateTime.Now.Day);

		dtpck_checkout.MinimumDate = dtpck_checkin.Date.AddDays(1);
		dtpck_checkout.MaximumDate = dtpck_checkin.Date.AddMonths(6);
    }
    private async void BtnAvancar_Pressed(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnAvancar.ScaleTo(0.95, 80),
            BtnAvancar.FadeTo(0.8, 80)
        );
    }

    private async void BtnAvancar_Released(object sender, EventArgs e)
    {
        await Task.WhenAll(
            BtnAvancar.ScaleTo(1, 80),
            BtnAvancar.FadeTo(1, 80)
        );
    }
    private async void Button_Clicked(object sender, EventArgs e)
    {

		try
		{
			Hospedagens h = new Hospedagens 
			{
			QuartoSelecionado = (quarto) pck_quarto.SelectedItem,
			QntAdultos= Convert.ToInt32(stp_adultos.Value),
			QntCriancas= Convert.ToInt32(stp_criancas.Value),
			DataCheckin= dtpck_checkin.Date,
			DataCheckout= dtpck_checkout.Date,
			}
			
			;



			await Navigation.PushAsync(new HospedagemContratada() 
			{
			BindingContext = h
			});
		}
		catch (Exception ex)
		{

			await DisplayAlert("Ops zé zicou o bagui", ex.Message, "Ok");
		}
    }

    private void dtpck_checkin_DateSelected(object sender, DateChangedEventArgs e)
    {
		DatePicker elemento = sender as DatePicker;
		DateTime data_selecionada_checkin = elemento.Date;

		dtpck_checkout.MinimumDate = data_selecionada_checkin.AddDays(1);
		dtpck_checkout.MaximumDate = data_selecionada_checkin.AddMonths(6);
    }
   
}

