using System;
using Microsoft.Maui.Controls;

namespace Odev2
{
    public partial class KrediHesaplamaPage : ContentPage
    {
        public KrediHesaplamaPage()
        {
            InitializeComponent();

            KrediTuruPicker.SelectedIndex = 0;
        }

        private void VadeSlider_ValueChanged(object sender, ValueChangedEventArgs e)
        {
            int vade = (int)e.NewValue;

            VadeLabel.Text = $"Seçilen Vade: {vade} ay";
        }
        private void HesaplaButton_Clicked(object sender, EventArgs e)
        {
            // Kullanýcý giriþlerini kontrol et
            if (!double.TryParse(KrediTutariEntry.Text, out double tutar) || tutar <= 0)
            {
                SonucLabel.Text = "Lütfen geçerli bir Kredi Tutarý girin!";
                return;
            }

            if (!double.TryParse(FaizOraniEntry.Text, out double yillikFaiz) || yillikFaiz <= 0)
            {
                SonucLabel.Text = "Lütfen geçerli bir Faiz Oraný girin!";
                return;
            }

            int vade = (int)VadeSlider.Value;
            string krediTuru = KrediTuruPicker.SelectedItem.ToString();

            double kkdf = 0;
            double bsmv = 0;

            switch (krediTuru)
            {
                case "Ýhtiyaç Kredisi":
                    kkdf = 0.15; // %15
                    bsmv = 0.10; // %10
                    break;
                case "Taþýt Kredisi":
                    kkdf = 0.15; // %15
                    bsmv = 0.05; // %5
                    break;
                case "Konut Kredisi":
                    kkdf = 0;
                    bsmv = 0;
                    break;
                case "Ticari Krediler":
                    kkdf = 0;
                    bsmv = 0.05;
                    break;
            }

            double aylikOran = yillikFaiz / 12 / 100;

  
            double brutFaiz = aylikOran + (aylikOran * bsmv) + (aylikOran * kkdf);

            double aylikTaksit = (Math.Pow(1 + brutFaiz, vade) * brutFaiz) / (Math.Pow(1 + brutFaiz, vade) - 1) * tutar;

            double toplamOdeme = aylikTaksit * vade;
            double toplamFaiz = toplamOdeme - tutar;

            // Sonucu ekrana yaz
            SonucLabel.Text = $"Aylýk Taksit: {aylikTaksit:F2} TL\n" +
                              $"Toplam Ödeme: {toplamOdeme:F2} TL\n" +
                              $"Toplam Faiz: {toplamFaiz:F2} TL";
        }
        }
    }