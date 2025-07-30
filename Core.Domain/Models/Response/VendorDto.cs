using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Models.Response
{
    public class VendorDto
    {
        public string? VendorName { get; set; }
        public string? LegalName { get; set; }
        public string? DbaName { get; set; }
        public string? VendorType { get; set; }
        public string? BusinessType { get; set; }
        public string? IndustryCode { get; set; }
        public string? IndustryDescription { get; set; }
        public string? BusinessSize { get; set; }
        public DateTime? EstablishedDate { get; set; }
        public int? EmployeeCount { get; set; }
        public string? Website { get; set; }
        public string? PrimaryLanguage { get; set; }
        public string? TimeZone { get; set; }
        public DateTime? FiscalYearEnd { get; set; }
        public bool PreferredVendor { get; set; }
        public bool StrategicVendor { get; set; }
        public List<string>? ApprovedCategories { get; set; }
        public List<string>? RestrictedCategories { get; set; }
        public int? PaymentTermId { get; set; }
        public string? FunctionalCurrency { get; set; }
        public string? PresentationCurrency { get; set; }
        public bool IsActive { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }

        public List<VendorContactDto>? Contacts { get; set; }
        public List<VendorAddressDto>? Addresses { get; set; }
        public List<VendorBankAccountDto>? BankAccounts { get; set; }
        public List<VendorCertificationDto>? Certifications { get; set; }

    }

    public class VendorContactDto
    {
        public string? ContactType { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? FullName { get; set; }
        public string? Title { get; set; }
        public string? Department { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }
        public string? Fax { get; set; }
        public string? Extension { get; set; }
        public bool AuthorizedSignatory { get; set; }
        public decimal? AuthorizationLimit { get; set; }
        public bool PrimaryContact { get; set; }
        public bool ReceivesInvoices { get; set; }
        public bool ReceivesPoAcknowledgments { get; set; }
        public bool ReceivesPaymentNotifications { get; set; }
        public string? PreferredCommunicationMethod { get; set; }
        public string? LanguagePreference { get; set; }
        public bool BackgroundVerified { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string? SecurityClearanceLevel { get; set; }
        public bool IsDelete {  get; set; }
        public bool IsActive {  get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }

    public class VendorAddressDto
    {
        public string? AddressType { get; set; }
        public string? AddressName { get; set; }
        public string? AddressLine1 { get; set; }
        public string? AddressLine2 { get; set; }
        public string? AddressLine3 { get; set; }
        public string? City { get; set; }
        public string? StateProvince { get; set; }
        public string? PostalCode { get; set; }
        public string? CountryCode { get; set; }
        public string? TaxJurisdiction { get; set; }
        public string? LegalJurisdiction { get; set; }
        public string? RegulatoryZone { get; set; }
        public decimal? Latitude { get; set; }
        public decimal? Longitude { get; set; }
        public string? TimeZone { get; set; }
        public bool AddressVerified { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string? VerificationService { get; set; }
        public bool IsPrimary { get; set; }
        public bool IsDefaultBilling { get; set; }
        public bool IsDefaultShipping { get; set; }
        public DateTime? EffectiveDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public bool IsActive { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }
    public class VendorBankAccountDto
    {
        public string? BankName { get; set; }
        public string? BankCode { get; set; }
        public string? BankAddress { get; set; }
        public string? BankCountryCode { get; set; }
        public string? AccountNumber { get; set; }
        public string? AccountName { get; set; }
        public string? AccountType { get; set; }
        public string? AccountCurrency { get; set; }
        public string? Iban { get; set; }
        public string? SwiftCode { get; set; }

        public bool IsPrimary { get; set; }
        public List<string>? PaymentMethods { get; set; }

        public string? BankVerificationStatus { get; set; }
        public DateTime? VerificationDate { get; set; }
        public string? VerificationDocument { get; set; }

        public bool RequiresDualAuthorization { get; set; }
        public string? SanctionsScreeningStatus { get; set; }
        public DateTime? LastSanctionsCheck { get; set; }
        public bool? IsActive { get; set; }
        public int ScreenId { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }

    public class VendorCertificationDto
    {
        public string? CertificationType { get; set; }
        public string? CertificationName { get; set; }
        public string? CertifyingBody { get; set; }
        public string? CertificationNumber { get; set; }

        public DateTime IssueDate { get; set; }
        public DateTime? ExpiryDate { get; set; }
        public DateTime? RenewalDate { get; set; }

        public string? CertificateFilePath { get; set; }
        public string? CertificateUrl { get; set; }
        public string? VerificationStatus { get; set; }

        public bool IsMandatory { get; set; }
        public string? BusinessJustification { get; set; }
        public string? RiskIfExpired { get; set; }

        public int? RenewalNotificationDays { get; set; }
        public DateTime? LastVerificationDate { get; set; }
        public DateTime? NextVerificationDate { get; set; }
        public bool IsActive { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
    }

}
