using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class VendorContact:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();
        public int VendorId { get; set; }
        public Vendors Vendor { get; set; }

        // Contact Info
        public string ContactType { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string FullName { get; set; }
        public string Title { get; set; }
        public string Department { get; set; }

        // Communication
        public string Email { get; set; }
        public string Phone { get; set; }
        public string Mobile { get; set; }
        public string Fax { get; set; }
        public string Extension { get; set; }

        // Authorization
        public bool AuthorizedSignatory { get; set; } = false;
        public decimal? AuthorizationLimit { get; set; }
        public byte[] SignatureSpecimen { get; set; }

        // Preferences
        public bool PrimaryContact { get; set; } = false;
        public bool ReceivesInvoices { get; set; } = false;
        public bool ReceivesPoAcknowledgments { get; set; } = false;
        public bool ReceivesPaymentNotifications { get; set; } = false;
        public string PreferredCommunicationMethod { get; set; } = "EMAIL";
        public string LanguagePreference { get; set; } = "en";

        // Compliance
        public bool BackgroundVerified { get; set; } = false;
        public DateTime? VerificationDate { get; set; }
        public string SecurityClearanceLevel { get; set; }
        public bool IsActive { get; set; } = false;

    }

}
