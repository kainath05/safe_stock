using SafeStock.Models;
using SafeStock.Repos;
using SafeStock.Services;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class ClimatePage : ContentPage
{
	public ClimatePage(IoTHubService iotHubService)
	{
		InitializeComponent();
        var climateData = ClimateRepository.GetClimateData().FirstOrDefault();
        var viewModel = new ClimateViewModel(climateData ?? new ClimateData(), iotHubService);
        BindingContext = viewModel;
        viewModel.UnknownErrorOccurred += OnUnknownErrorOccurred;
    }

    private async void OnUnknownErrorOccurred(object? sender, string message)
    {
        await DisplayAlert("Error", message, "OK");
    }

}