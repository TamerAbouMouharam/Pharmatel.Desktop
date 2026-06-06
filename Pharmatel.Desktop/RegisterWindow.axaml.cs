using System.Net.Http;
using System.Net.Http.Json;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using Pharmatel.Desktop.Dto;

namespace Pharmatel.Desktop;

public partial class RegisterWindow : Window
{
    public RegisterWindow()
    {
        InitializeComponent();
    }

    public async void BtnRegiterClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var username = txtUser.Text;
        var role = "PHARMACY";
        var email = txtEmail.Text;
        var password = txtPass.Text;
        var phone = txtPhone.Text;
        var pharmacy = txtPharmacy.Text;
        var pharmacist = txtPharmacist.Text;
        var lat = double.Parse(txtLat.Text ?? "0");
        var lng = double.Parse(txtLng.Text ?? "0");

        if(username is null || password is null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Error", "Username and password cannot be empty.", ButtonEnum.Ok).ShowAsync();
            return;
        }

        var registerDto = new RegisterRequest(username, password, role, string.Empty, email, phone, pharmacy, pharmacist, lat, lng);

        HttpRequestMessage request = new(HttpMethod.Post, "http://localhost:8080/api/auth/register");

        request.Content = JsonContent.Create(registerDto);

        HttpResponseMessage response = await new HttpClient().SendAsync(request);

        if(response.StatusCode == System.Net.HttpStatusCode.Created)
        {
            var result = await MessageBoxManager.GetMessageBoxStandard("Ok", "Registration Completed Succesfully, Do You Want to Login Now?", ButtonEnum.YesNo).ShowAsync();
            if(result == ButtonResult.Yes)
            {
                var mainWindow = new MainWindow();
                mainWindow.Show();
            }

            this.Close();
            return;
        }
        
        await MessageBoxManager.GetMessageBoxStandard("Error", "Something gone wrong...", ButtonEnum.Ok).ShowAsync();
    }
}