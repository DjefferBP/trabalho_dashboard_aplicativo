using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;
using AppNuvemMobile.Models;
using AppNuvem.Controller;

namespace AppNuvemMobile
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PageCadastrarMaquina : ContentPage
    {
        public PageCadastrarMaquina()
        {
            InitializeComponent();
        }

        private async void btnCadastrar_Clicked(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtMaquinaId.Text) || string.IsNullOrEmpty(txtPecasBoas.Text)
                || string.IsNullOrEmpty(txtPecasDefeituosas.Text) || pickerStatus.SelectedIndex < 0)
            {
                await DisplayAlert("Erro", "Preencha todos os campos!", "OK");
                LimparCampos();
                return;
            }

            if (!int.TryParse(txtMaquinaId.Text, out int maquinaId)
                || !int.TryParse(txtPecasBoas.Text, out int pecasBoas)
                || !int.TryParse(txtPecasDefeituosas.Text, out int pecasDefeituosas))
            {
                await DisplayAlert("Erro", "ID da máquina e quantidades devem ser números inteiros!", "OK");
                LimparCampos();
                return;
            }

            string status = pickerStatus.SelectedItem.ToString();
            if (status != "Operando" && status != "Parada")
            {
                await DisplayAlert("Erro", "Status inválido!", "OK");
                return;
            }


            RegistroProducao rp = new RegistroProducao()
            {
                maquina_id = maquinaId,
                pecas_boas = pecasBoas,
                pecas_defeituosas = pecasDefeituosas,
                status = status
            };

            MySQLCon.CriarRegistro(rp);

            await DisplayAlert("Sucesso", "Registro cadastrado com sucesso!", "OK");
            await Navigation.PopAsync();

            LimparCampos();
        }

        private void LimparCampos()
        {
            txtMaquinaId.Text = string.Empty;
            txtPecasBoas.Text = string.Empty;
            txtPecasDefeituosas.Text = string.Empty;
            pickerStatus.SelectedIndex = -1;
        }
    }
}