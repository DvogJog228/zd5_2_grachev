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
    public partial class ResultPage : ContentPage
    {
        public ResultPage() { InitializeComponent(); }

        private void BtnStatic_Clicked(object sender, System.EventArgs e)
        {
            // По заданию Варианта 2: показать МАКСИМАЛЬНОЕ значение из слайдера
            // Находим слайдер на второй странице (индекс 1 в CarouselPage)
            var carousel = this.Parent as CarouselPage;
            if (carousel != null)
            {
                var sliderPage = carousel.Children[1] as SliderPage;
                if (sliderPage != null)
                {
                    // Получаем максимальное значение слайдера (Maximum)
                    double maxValue = sliderPage.MySlider.Maximum;
                    LblResult.Text = $"Максимальное значение слайдера: {maxValue}";
                }
            }
        }
    }
}