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
    public partial class CalculatorPage : ContentPage
    {
        public CalculatorPage(string surname)
        {
            InitializeComponent();
            // Передаем фамилию в Label
            LblUserSurname.Text = $"Здравствуйте, {surname}!";
        }
    }
}