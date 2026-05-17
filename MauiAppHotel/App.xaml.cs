
using MauiAppHotel.Models;

namespace MauiAppHotel
{
    public partial class App : Application
    {
        public List<quarto> lista_de_quartos = new List<quarto>()
        {
         new quarto()
         {
           Descricao = "Suíte Super Luxo",
           ValorDiariaAdulto = 110.0 ,
           ValorDiariaCrianca = 55.0
         },
          new quarto()
         {
           Descricao = "Suíte Luxo",
           ValorDiariaAdulto = 60.0 ,
           ValorDiariaCrianca = 25.0
         },
           new quarto()
         {
           Descricao = "Suíte Single",
           ValorDiariaAdulto = 45.0 ,
           ValorDiariaCrianca = 10.0
         },
             new quarto()
         {
           Descricao = "Suíte Pobre",
           ValorDiariaAdulto = 15.0 ,
           ValorDiariaCrianca = 2.0
         },

        };
        public App()
        {
            InitializeComponent();

            MainPage = new NavigationPage(new Views.ContratacaoHospedagens());
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = base.CreateWindow(activationState);

            window.Width = 400;
            window.Height = 600;

            return window; 
        }
    }
}
