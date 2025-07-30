using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class VendorCertification:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();
        public string CertificationType { get; set; }
        public string CertificationName { get; set; }
        public string CertifyingBody { get; set; }
        public string CertificationNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? RenewalDate { get; set; }

        public string CertificateFilePath { get; set; }
        public string CertificateUrl { get; set; }
        public string VerificationStatus { get; set; }

        public bool IsMandatory { get; set; }
        public string BusinessJustification { get; set; }
        public string RiskIfExpired { get; set; }

        public int? RenewalNotificationDays { get; set; }
        public DateTime? LastVerificationDate { get; set; }
        public DateTime? NextVerificationDate { get; set; }
        public bool IsActive { get; set; }

    }
}
