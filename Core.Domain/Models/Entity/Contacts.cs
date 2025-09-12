using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Models.Common;

namespace Core.Domain.Models.Entity
{
    public class Contacts:AuditFields
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int Id { get; set; }
        public Guid ExtId { get; set; } = Guid.NewGuid();
        public string ContactOwner { get; set; }
        public int? LeadSourceId { get; set; }
        public int? CustId { get; set; }
        public int? Currency { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string AccountName { get; set; } 
        public int? JobTitleId { get; set; }
        public string Email { get; set; }
        public string? SecondaryEmail { get; set; }
        public int? VatId { get; set; }
        public int? ContactTypeId { get; set; }
        public string? Shareholder { get; set; }
        public int? DepartmentId { get; set; }
        public string? Phone { get; set; }
        public string? HomePhone { get; set; }
        public string? OtherPhone { get; set; }
        public string? Fax { get; set; }
        public string? Mobile { get; set; }
        public int? AssistantId { get; set; }
        public int? AssistantPhone { get; set; }
        public int? ReportingTo { get; set; }
        public string? SkypeId { get; set; }
        public string? TwitterId { get; set; }
        public int? EmployeeAddress { get; set; }
        public int? CityId { get; set; }
        public int? CustomerCompanyId { get; set; }
        public int? SourceId { get; set; }
        public int? CountryId { get; set; }
        public bool IsActive { get; set; } 
    }
}
