using Microsoft.Maui.Controls;
using System;

namespace Odev2
{

    public partial class RenkSeciciPage : ContentPage
    {
        Random random = new Random();

        public RenkSeciciPage()
        {
            InitializeComponent();
            GuncelleRenk();
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            GuncelleRenk();
        }

        private void GuncelleRenk()
        {
            int r = (int)RedSlider.Value;
            int g = (int)GreenSlider.Value;
            int b = (int)BlueSlider.Value;

            RedLabel.Text = r.ToString();
            GreenLabel.Text = g.ToString();
            BlueLabel.Text = b.ToString();

            string renkKod = $"#{r:X2}{g:X2}{b:X2}";
            RenkKodLabel.Text = renkKod;

            // Arka planý güncelle
            this.BackgroundColor = Color.FromRgb(r, g, b);
        }

        private async void Kopyala_Clicked(object sender, EventArgs e)
        {
            string renkKod = RenkKodLabel.Text;
            await Clipboard.SetTextAsync(renkKod);
            await DisplayAlert("Kopyalandý", $"{renkKod}", "OK");
        }

        private void RastgeleRenk_Clicked(object sender, EventArgs e)
        {
            RedSlider.Value = random.Next(0, 256);
            GreenSlider.Value = random.Next(0, 256);
            BlueSlider.Value = random.Next(0, 256);
        }
    }
}