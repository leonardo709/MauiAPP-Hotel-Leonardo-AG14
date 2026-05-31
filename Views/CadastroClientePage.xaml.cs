namespace MauiAppHotel.Views;

public partial class CadastroClientePage : ContentPage
{
    public CadastroClientePage()
    {
        InitializeComponent();
    }

    private async void OnCadastrarFinalizarClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtNome.Text) ||
            string.IsNullOrWhiteSpace(txtContato.Text) ||
            string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            await DisplayAlert("Atenção", "Preencha nome, contato e e-mail.", "OK");
            return;
        }

        await DisplayAlert("Reserva finalizada",
            $"Cliente: {txtNome.Text}\nContato: {txtContato.Text}\nE-mail: {txtEmail.Text}",
            "OK");

        await Navigation.PopToRootAsync();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}