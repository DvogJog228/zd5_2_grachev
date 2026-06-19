using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Xamarin.Forms;
using Xamarin.Forms.Xaml;

namespace App1
{
    [XamlCompilation(XamlCompilationOptions.Compile)]
    public partial class WelcomePage : ContentPage
    {
        public WelcomePage() { InitializeComponent(); }

        private void BtnSignIn_Clicked(object sender, System.EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EntryName.Text) || string.IsNullOrWhiteSpace(EntrySurname.Text))
            {
                LblError.Text = "Заполните поля!";
                LblError.IsVisible = true;
                return;
            }

            // Сохраняем фамилию в статический класс для передачи между страницами Carousel
            AppData.Surname = EntrySurname.Text;
            LblError.IsVisible = false;

            // Переход на второй экран CarouselPage (индекс 1)
            var carousel = this.Parent as CarouselPage;
            if (carousel != null) carousel.CurrentPage = carousel.Children[1];
        }
    }
}