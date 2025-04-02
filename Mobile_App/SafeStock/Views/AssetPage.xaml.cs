using Microsoft.Maui.Controls;
using SafeStock.ViewModels;

namespace SafeStock.Views
{
    public partial class AssetPage : ContentPage
    {
        public AssetPage()
        {
            InitializeComponent();
            BindingContext = new AssetViewModel();
        }
    }
}
