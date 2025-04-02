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
    }

}