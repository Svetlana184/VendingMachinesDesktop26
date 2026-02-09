using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace VendingMachinesDesktop26.Model
{
    public partial class VendingMachine
    {
        public string idVendingMachine { get; set; } = null!;

        public string? name { get; set; }

        public string? model { get; set; }

        public string? payment { get; set; }

        public decimal? totalIncome { get; set; }

        public int serialNumber { get; set; }

        public int? inventNumber { get; set; }

        public string? company { get; set; }

        public DateTime? createdDate { get; set; }

        public DateTime? installDate { get; set; }

        public DateTime? lastMaintenanceDate { get; set; }

        public int? verificationIntervalMonths { get; set; }

        public int? hoursResourse { get; set; }

        public DateTime? nextMaintenanceDate { get; set; }

        public int? maintenanceHours { get; set; }

        public string status { get; set; } = null!;

        public string? country { get; set; }

        public DateTime? inventarizationDate { get; set; }

        public string? idUser { get; set; }

        public string? rfidCash { get; set; }

        public string? notes { get; set; }

        public string? location { get; set; }

        public string? workMode { get; set; }

        public string? rfidLoading { get; set; }

        public string? kitOnlineId { get; set; }

        public string? criticalThresholdTemplate { get; set; }

        public string? servicePriority { get; set; }

        public string? manager { get; set; }

        public string? notificationTemplate { get; set; }

        public string? workingHours { get; set; }

        public string? engineer { get; set; }

        public string? place { get; set; }

        public string? Operator { get; set; }

        public string? technician { get; set; }

        public string? rfidService { get; set; }

        public string? coordinates { get; set; }

        public string? timezone { get; set; }

        public DateTime? nextVerificationDate { get; set; }
    }
}
