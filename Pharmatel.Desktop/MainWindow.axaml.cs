using Avalonia.Controls;
using Pharmatel.Desktop.Dto;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;
using System.Net.Http;
using System.Threading.Tasks;
using System.Net.Http.Json;
using System;

namespace Pharmatel.Desktop;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    public async void BtnLoginClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var username = txtUser.Text;
        var password = txtPass.Text;

        if(username is null || password is null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Error", "Username and password cannot be empty.", ButtonEnum.Ok).ShowAsync();
            return;
        }

        var loginDto = new LoginDto(username, password, "PHARMACY");

        HttpRequestMessage request = new(HttpMethod.Post, "http://localhost:8080/api/auth/login");

        request.Content = JsonContent.Create(loginDto);

        HttpResponseMessage response = await new HttpClient().SendAsync(request);

        if(response.StatusCode != System.Net.HttpStatusCode.OK)
        {
            await MessageBoxManager.GetMessageBoxStandard("Error", "Login failed. Please check your credentials.", ButtonEnum.Ok).ShowAsync();
            return;
        }

        SessionInfo.Session = await response.Content.ReadFromJsonAsync<AuthResponse>();

        var dashboard = new Dashboard();
        dashboard.Show();

        this.Close();
    }

    public void BtnSignupClick(object sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var registerWindow = new RegisterWindow();
        registerWindow.Show();

        this.Close();
    }
}