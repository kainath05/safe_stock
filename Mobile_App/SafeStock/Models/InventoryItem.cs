using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SafeStock.Models
{
    public class InventoryItem
    {
        [Key]
        public int ItemId { get; set; }
        [Required]
        public required string Name { get; set; }
        public bool IsSecured { get; set; }
        public bool MotionDetected { get; set; }
        public DateTime LastUpdated { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="isSecured"></param>
        /// <param name="motionDetected"></param>
        public void UpdateSecurityStatus(bool isSecured, bool motionDetected)
        {
            IsSecured = isSecured;
            MotionDetected = motionDetected;
            LastUpdated = DateTime.Now;
        }
    }
}
