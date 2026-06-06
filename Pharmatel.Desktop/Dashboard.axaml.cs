using System.Net.Http;
using System.Net.Http.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media;
using Pharmatel.Desktop.Dto;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Net;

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

    private async void BtnAddClick(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if(txtPatient.Text is null || txtMedicine.Text is null || txtDose.Text is null || txtFrequency.Text is null || startDate.SelectedDate is null || endDate.SelectedDate is null)
        {
            await MessageBoxManager.GetMessageBoxStandard("خطأ", "أحد الحقول المطلوبة لم تتم تعبئته", ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return;
        }

        HttpRequestMessage getPatient = new HttpRequestMessage(HttpMethod.Get, $"http://localhost:8080/api/patients/by-username/{txtPatient.Text}");

        HttpResponseMessage patientResponse = await new HttpClient().SendAsync(getPatient);

        if(patientResponse.StatusCode == HttpStatusCode.NotFound)
        {
            await MessageBoxManager.GetMessageBoxStandard("خطأ", "لا يوجد مريض بهذا الاسم", ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return;
        }

        
    }
}