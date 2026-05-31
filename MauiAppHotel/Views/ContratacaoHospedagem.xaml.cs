namespace MauiAppHotel.Views;

public partial class ContratacaoHospedagem : ContentPage
{
    public ContratacaoHospedagem()
    {
        InitializeComponent();
    }
    private async void Button_Clicked_Sobre(object sender, EventArgs e)
    {
        // Navega para a tela Sobre
        await Navigation.PushAsync(new Sobre());
    }
}