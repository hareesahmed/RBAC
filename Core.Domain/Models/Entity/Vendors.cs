using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class Vendors:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();

        // Basic Identification
        public string VendorName { get; set; }
        public string LegalName { get; set; }
        public string DbaName { get; set; }
        public string VendorType { get; set; } = "SUPPLIER";

        // Business Classification
        public string BusinessType { get; set; }
        public string IndustryCode { get; set; }
        public string IndustryDescription { get; set; }
        public string BusinessSize { get; set; }

        // Operational Details
        public DateTime? EstablishedDate { get; set; }
        public int? EmployeeCount { get; set; }
        public string Website { get; set; }
        public string PrimaryLanguage { get; set; } = "en";
        public string TimeZone { get; set; }
        public DateTime? FiscalYearEnd { get; set; }

        // Procurement Classification
        public bool PreferredVendor { get; set; } = false;
        public bool StrategicVendor { get; set; } = false;
        public List<string> ApprovedCategories { get; set; }
        public List<string> RestrictedCategories { get; set; }

        // Financial Information
        public int? PaymentTermId { get; set; }
        public string FunctionalCurrency { get; set; }
        public string PresentationCurrency { get; set; }

        // Audit
        public int VersionNumber { get; set; } = 1; 
        public bool IsActive { get; set; } = false;

        // Navigation
        public List<VendorContact> Contacts { get; set; }
        public List<VendorAddress> Addresses { get; set; }
        public List<VendorBankAccount> BankAccounts { get; set; }
        public List<VendorCertification> Certifications { get; set; }
    }

}
