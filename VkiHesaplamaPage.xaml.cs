using Microsoft.Maui.Controls;

namespace Odev2
{
    public partial class VkiHesaplamaPage : ContentPage
    {
        public VkiHesaplamaPage()
        {
            InitializeComponent();
            HesaplaVeGuncelle();
        }

        private void OnSliderValueChanged(object sender, ValueChangedEventArgs e)
        {
            HesaplaVeGuncelle();
        }

        private void HesaplaVeGuncelle()
        {
            double kilo = KiloSlider.Value;
            double boyCm = BoySlider.Value;
            double boyMetre = boyCm / 100;

            double vki = kilo / (boyMetre * boyMetre);

            KiloLabel.Text = $"{kilo:F1} kg";
            BoyLabel.Text = $"{boyCm:F1} cm";
            VkiLabel.Text = vki.ToString("F2");
            KategoriLabel.Text = VkiKategori(vki);
        }

        private string VkiKategori(double vki)
        {
            if (vki < 16) return "Ýleri Düzeyde Zayýf";
            if (vki < 17) return "Orta Düzeyde Zayýf";
            if (vki < 18.5) return "Hafif Düzeyde Zayýf";
            if (vki < 25) return "Normal Kilolu";
            if (vki < 30) return "Hafif Þiþman / Fazla Kilolu";
            if (vki < 35) return "1. Derece Obez";
            if (vki < 40) return "2. Derece Obez";
            return "3. Derece Obez / Morbid Obez";
        }
    }
}
