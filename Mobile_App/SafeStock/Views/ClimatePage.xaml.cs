using SafeStock.Models;
using SafeStock.Repos;
using SafeStock.ViewModels;

namespace SafeStock.Views;

public partial class ClimatePage : ContentPage
{
	public ClimatePage()
	{
		InitializeComponent();
        var climateData = ClimateRepository.GetClimateData().FirstOrDefault();
        var viewModel = new ClimateViewModel(climateData ?? new ClimateData());
        BindingContext = viewModel;
        viewModel.OnNoiseDetected += ViewModel_OnNoiseDetected;
    }

    private async void ViewModel_OnNoiseDetected(object sender, EventArgs e)
    {
        //not working
        await DisplayAlert("Alert", "Noise detected!", "OK");
    }

}