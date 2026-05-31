using Microsoft.Maui.ApplicationModel;

namespace MauiAppHotel.Views;

public partial class SobrePage : ContentPage
{
    public SobrePage()
    {
        InitializeComponent();
        BindingContext = new SobreViewModel();
    }

    private async void OnVoltarClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }

    private sealed class SobreViewModel
    {
        public string AppName => $"App: {AppInfo.Name}";
        public string AppVersion => $"Versão: {AppInfo.VersionString}";
        public string DeveloperName => "Desenvolvedor: Leonardo Santanna Campos";
    }
}
