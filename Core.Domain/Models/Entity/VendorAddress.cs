using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class VendorAddress:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();

        public int VendorId { get; set; }
        public Vendors Vendor { get; set; }

        // Classification
        public string AddressType { get; set; }
        public string AddressName { get; set; }

        // Address
        public string AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string City { get; set; }
        public string StateProvince { get; set; }
        public string PostalCode { get; set; }
        public string CountryCode { get; set; }

        // Jurisdiction
        public string TaxJurisdiction { get; set; }
        public string LegalJurisdiction { get; set; }
        public string RegulatoryZone { get; set; }

        // Geo
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string TimeZone { get; set; }

        // Validation
        public bool AddressVerified { get; set; } = false;
        public DateTime? VerificationDate { get; set; }
        public string VerificationService { get; set; }

        // Flags
        public bool IsPrimary { get; set; } = false;
        public bool IsDefaultBilling { get; set; } = false;
        public bool IsDefaultShipping { get; set; } = false;

        // Status
        public DateTime? EffectiveDate { get; set; } = DateTime.UtcNow;
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; } = false;
    }

}
