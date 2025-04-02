using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using SafeStock.Models;
using SafeStock.Repos;

namespace SafeStock.ViewModels
{
    //KAB Innovations 
    //Winter 2025
    //App Dev 3
    //Description: View model to show asset data
    public class AssetViewModel : INotifyPropertyChanged
    {
        public ObservableCollection<Asset> Assets { get; set; }

        private Asset _selectedAsset;
        public Asset SelectedAsset
        {
            get => _selectedAsset;
            set
            {
                _selectedAsset = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(SelectedAssetStatus));
            }
        }

        public string SelectedAssetStatus => SelectedAsset != null ? SelectedAsset.Status : "Select an asset";

        public double GeoFenceRadius
        {
            get => SelectedAsset?.GeoFenceRadius ?? 50.0;
            set
            {
                if (SelectedAsset != null)
                {
                    SelectedAsset.GeoFenceRadius = value;
                    OnPropertyChanged();
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public AssetViewModel()
        {
            Assets = new ObservableCollection<Asset>(AssetRepository.GetAssets());
            if (Assets.Count > 0)
            {
                SelectedAsset = Assets[0];
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
