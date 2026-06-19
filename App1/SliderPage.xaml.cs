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
    public partial class SliderPage : ContentPage
    {
        public SliderPage()
        {
            InitializeComponent();
            // Отображаем переданную фамилию (стилизована как Sign in)
            LblGreeting.Text = $"Привет, {AppData.Surname}!";

            MySlider.ValueChanged += (s, e) => {
                LblSliderVal.Text = e.NewValue.ToString("F0");
            };
        }
    }
}