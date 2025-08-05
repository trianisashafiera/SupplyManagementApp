using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;
using SupplyManagementApp.Models;

namespace SupplyManagementApp.Models
{
    public class Approval
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string Status { get; set; } // Pending, Approved, Rejected
        public string ApprovedBy { get; set; }
        public DateTime ApprovedAt { get; set; }

        public Company Company { get; set; } // navigasi
    }
}
