using MauiApp1.Models;
using System.Diagnostics;
namespace MauiApp1;
    public partial class MainPage : ContentPage
    {
        int count = 0;

        public MainPage()
        {
            InitializeComponent();
        }   



        private void SorteioButton_Clicked(object sender, EventArgs e)
        {
        try
        {
            int lados = Convert.ToInt16(LadosEntry.Text);
            Dado dado = new Dado(lados);
            ResultadoLabel.Text = Convert.ToString(dado.SorteiaNumero());
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.ToString());
        }

        /*
        //Sortear um número aleatório entre 1 e 6
        Random aleatorio = new Random();
        int numeroSorteado = aleatorio.Next(1, 7);
        //Exibe os valores na tela
        ResultadoLabel.Text = numeroSorteado.ToString();

        DadoImage.Source = $"dado{numeroSorteado}.png";
        */
        }

        private void OnTextChanged(object sender, TextChangedEventArgs e)
        {
            var entry = (Entry)sender;
            string text = entry.Text;

            // Remove qualquer caractere que não seja número
            string newText = new string(text.Where(c => char.IsDigit(c)).ToArray());

            if (text != newText)
            {
                entry.Text = newText;
            }
        }
}
