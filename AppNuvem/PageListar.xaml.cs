using AppNuvem.Controller;

using AppNuvemMobile;
using AppNuvemMobile.Models;
using System;
using System.Collections.Generic;
using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace AppNuvem
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class PageListar : ContentPage
    {
        public PageListar()
        {
            InitializeComponent();
        }

        private void lsvRegistros_ItemSelected(object sender, SelectedItemChangedEventArgs e)
        {
            if (e.SelectedItem != null)
            {
                NavegarRegistro(e.SelectedItem as RegistroProducao);
                ((ListView)sender).SelectedItem = null; 
            }
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            lsvRegistros.ItemsSource = MySQLCon.ListaRegistros();
        }

        void NavegarRegistro(RegistroProducao registro)
        {
            PageUpDel updel = new PageUpDel(registro);
            Navigation.PushAsync(updel);
        }

        private void btnNovo_Clicked(object sender, EventArgs e)
        {
            Navigation.PushAsync(new PageCadastrarMaquina());
        }
    }
}