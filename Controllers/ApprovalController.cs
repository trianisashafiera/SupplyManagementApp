using Microsoft.AspNetCore.Mvc;
using SupplyManagementApp.Data;
using SupplyManagementApp.Models;

namespace SupplyManagementApp.Controllers
{
    public class ApprovalController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ApprovalController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var pendingCompanies = _context.Companies
                .Where(c => !c.IsApproved)
                .ToList();

            return View(pendingCompanies);
        }
        [HttpPost]
        public IActionResult Approve(int id)
        {
            var company = _context.Companies.Find(id);
            if (company != null)
            {
                company.IsApproved = true;

                // Tambah ke tabel Approval
                var approval = new Approval
                {
                    CompanyId = id,
                    Status = "Approved",
                    ApprovedBy = "Admin", // nanti pakai user login
                    ApprovedAt = DateTime.Now
                };
                _context.Approvals.Add(approval);

                // Tambah ke tabel Vendor (dummy dulu)
                var vendor = new Vendor
                {
                    CompanyId = id,
                    BusinessField = "Logistics",
                    CompanyType = "PT"
                };
                _context.Vendors.Add(vendor);

                _context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }

}

