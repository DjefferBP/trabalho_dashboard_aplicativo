using AppNuvem.Controller;
using AppNuvemMobile;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xamarin.Forms;

namespace AppNuvem
{
	public partial class MainPage : ContentPage
	{
		public MainPage()
		{
			InitializeComponent();
		}

		private void btnSair_Clicked(object sender, EventArgs e)
		{
			try
			{
				System.Diagnostics.Process.GetCurrentProcess().Kill();
			}
			catch (Exception ex)
			{
				DisplayAlert("Erro", $"Erro ao fechar o programa: {ex.Message}", "OK");
			}
        }

		private async void btnCadastrar_Clicked(object sender, EventArgs e)
		{
			await Navigation.PushAsync (new PageCadastrarMaquina());
		}

		private async void btnListar_Clicked(object sender, EventArgs e)
		{
			await Navigation.PushAsync (new PageListar());
		}

        private void AtualizarDashboard()
        {
            var registros = MySQLCon.ListaRegistros();

            int totalBoas = registros.Sum(r => r.pecas_boas);
            int totalDefeituosas = registros.Sum(r => r.pecas_defeituosas);
            double taxaPerda = 0;

            int totalProduzido = totalBoas + totalDefeituosas;
            if (totalProduzido > 0)
                taxaPerda = (double)totalDefeituosas / totalProduzido;

            lblTotalProduzido.Text = totalProduzido.ToString();
            lblTaxaPerda.Text = taxaPerda.ToString("P1"); 
        }

		protected override void OnAppearing()
		{
					base.OnAppearing();
			AtualizarDashboard();
        }
    }
}
