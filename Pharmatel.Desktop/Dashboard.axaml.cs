using System.Net.Http;
using System.Net.Http.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Pharmatel.Desktop.Dto;

namespace Pharmatel.Desktop;

public partial class Dashboard : Window
{
    public Dashboard()
    {
        InitializeComponent();
    }

    private async void LblTitleLoaded(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var id = SessionInfo.Session!.PharmacyId;
        HttpRequestMessage request = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:8080/api/pharmacies/{id}");

        HttpResponseMessage response = await new HttpClient().SendAsync(request);

        PharmacyDto? pharmacy = await response.Content.ReadFromJsonAsync<PharmacyDto>();

        lblTitle.Content = pharmacy!.Name;

    }
}