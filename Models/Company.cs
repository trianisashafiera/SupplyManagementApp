namespace SupplyManagementApp.Models
{
    public class Company
    {
        public int Id { get; set; }
        public string CompanyName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PhotoPath { get; set; }
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }

        public ICollection<Approval> Approvals { get; set; }
        public Vendor Vendor { get; set; }
    }
}
