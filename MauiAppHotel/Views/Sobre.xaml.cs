namespace MauiAppHotel.Views;

public partial class Sobre : ContentPage
{
    public Sobre()
    {
        InitializeComponent();
    }

    // Método executado ao clicar no botão Voltar
    private async void Button_Voltar_Clicked(object sender, EventArgs e)
    {
        // Fecha a tela atual e retorna para a anterior
        await Navigation.PopAsync();
    }
}