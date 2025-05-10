using SafeStock.Models;
using SafeStock.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Repos
{
    public class WarehouseRepositoryService
    {
        private readonly FirebaseService _firebaseService;

        public WarehouseRepositoryService(FirebaseService firebaseService)
        {
            _firebaseService = firebaseService;
        }

        /// <summary>
        /// Loads warehouses asynchronously from Firebase.
        /// </summary>
        public async Task<IEnumerable<Warehouse>> GetWarehousesAsync()
        {
            try
            {
                var warehouses = await _firebaseService.GetWarehousesAsync();
                return warehouses;
            }
            catch (Exception ex)
            {
                throw new Exception("Error loading assets from Firebase", ex);
            }
        }
    }
}
