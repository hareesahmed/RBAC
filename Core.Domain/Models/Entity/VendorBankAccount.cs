using Core.Domain.Models.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Entity
{
    public class VendorBankAccount:AuditFields
    {
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();
        public string BankName { get; set; }
        public string BankCode { get; set; }
        public string BankAddress { get; set; }
        public string BankCountryCode { get; set; }

        public string AccountNumber { get; set; }
        public string AccountName { get; set; }
        public string AccountType { get; set; }
        public string AccountCurrency { get; set; }
        public string Iban { get; set; }
        public string SwiftCode { get; set; }

        public bool IsPrimary { get; set; }
        public List<string> PaymentMethods { get; set; }

        public string BankVerificationStatus { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string VerificationDocument { get; set; }

        public bool RequiresDualAuthorization { get; set; }
        public string SanctionsScreeningStatus { get; set; }
        public DateTime? LastSanctionsCheck { get; set; }
        public bool IsActive { get; set; }
    }
}
