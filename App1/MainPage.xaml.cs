using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;

namespace App1
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }
        private async void BtnSignIn_Clicked(object sender, System.EventArgs e)
        {
            // 1. Проверка на заполнение полей
            if (string.IsNullOrWhiteSpace(EntryName.Text) || string.IsNullOrWhiteSpace(EntrySurname.Text))
            {
                LblError.Text = "Пожалуйста, заполните все поля!";
                LblError.IsVisible = true;
                return;
            }
            LblError.IsVisible = false;

            // 2. Переход на второй экран с передачей фамилии
            string surname = EntrySurname.Text;
            await Navigation.PushAsync(new CalculatorPage(surname));
        }
    }
}
