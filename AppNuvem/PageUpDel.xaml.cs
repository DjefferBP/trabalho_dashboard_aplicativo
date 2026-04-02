using AppNuvem.Controller;

using AppNuvemMobile.Models;
using System;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace AppNuvem
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PageUpDel : ContentPage
    {
        public RegistroProducao registro;

        public PageUpDel(RegistroProducao reg)
        {
            InitializeComponent();
            registro = reg;
        }

        private void btnAtualizar_Clicked(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txtMaquinaId.Text) ||
                string.IsNullOrEmpty(txtPecasBoas.Text) ||
                string.IsNullOrEmpty(txtPecasDefeituosas.Text) ||
                pickerStatus.SelectedItem == null)
            {
                DisplayAlert("Erro", "Preencha todos os campos corretamente!", "OK");
                return;
            }

            if (!int.TryParse(txtMaquinaId.Text, out int maquinaId) ||
                !int.TryParse(txtPecasBoas.Text, out int pecasBoas) ||
                !int.TryParse(txtPecasDefeituosas.Text, out int pecasDefeituosas))
            {
                DisplayAlert("Erro", "Valores numéricos inválidos!", "OK");
                return;
            }

            string status = pickerStatus.SelectedItem.ToString();
            if (status != "Operando" && status != "Parada")
            {
                DisplayAlert("Erro", "Status inválido!", "OK");
                return;
            }

            MySQLCon.AtualizarRegistro(new RegistroProducao
            {
                id = registro.id,
                maquina_id = maquinaId,
                pecas_boas = pecasBoas,
                pecas_defeituosas = pecasDefeituosas,
                status = status
            });

            DisplayAlert("Sucesso", "Registro atualizado com sucesso!", "OK");
            Navigation.PopAsync();
        }

        private void btnExcluir_Clicked(object sender, EventArgs e)
        {
            if (registro.id > 0)
            {
                MySQLCon.ExcluirRegistro(registro);
                DisplayAlert("Sucesso", "Registro excluído com sucesso!", "OK");
            }
            Navigation.PopAsync();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();


            txtId.Text = registro.id.ToString();
            txtMaquinaId.Text = registro.maquina_id.ToString();
            txtPecasBoas.Text = registro.pecas_boas.ToString();
            txtPecasDefeituosas.Text = registro.pecas_defeituosas.ToString();
            pickerStatus.SelectedItem = registro.status;
        }
    }
}