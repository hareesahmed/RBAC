using Core.Domain.Models.Common;
using MediatR;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Application.Contact.Command
{
    public class UpdateContactCommand : IRequest<ResponseEntity<bool>>
    {
        [Required(ErrorMessage = "ExtId is required.")]
        public Guid ExtId { get; set; }

        [Required(ErrorMessage = "Contact Owner is required")]
        [StringLength(100, ErrorMessage = "Contact Owner cannot exceed 100 characters")]
        public string ContactOwner { get; set; } = null!;

        public int? LeadSourceId { get; set; }
        public int? CustId { get; set; }
        public int? Currency { get; set; }

        [Required(ErrorMessage = "First Name is required")]
        [StringLength(100, ErrorMessage = "First Name cannot exceed 100 characters")]
        public string FirstName { get; set; } = null!;

        [Required(ErrorMessage = "Last Name is required")]
        [StringLength(100, ErrorMessage = "Last Name cannot exceed 100 characters")]
        public string LastName { get; set; } = null!;

        [Required(ErrorMessage = "Account Name is required")]
        [StringLength(100, ErrorMessage = "Account Name cannot exceed 100 characters")]
        public string AccountName { get; set; } = null!;

        public int? JobTitleId { get; set; }

        [Required(ErrorMessage = "Email is required")]
        [StringLength(100, ErrorMessage = "Email cannot exceed 100 characters")]
        public string Email { get; set; } = null!;

        [StringLength(100, ErrorMessage = "Secondary Email cannot exceed 100 characters")]
        public string? SecondaryEmail { get; set; }

        public int? VatId { get; set; }
        public int? ContactTypeId { get; set; }

        [StringLength(100, ErrorMessage = "Shareholder cannot exceed 100 characters")]
        public string? Shareholder { get; set; }

        public int? DepartmentId { get; set; }

        [StringLength(100, ErrorMessage = "Phone cannot exceed 100 characters")]
        public string? Phone { get; set; }

        [StringLength(100, ErrorMessage = "Home Phone cannot exceed 100 characters")]
        public string? HomePhone { get; set; }

        [StringLength(100, ErrorMessage = "Other Phone cannot exceed 100 characters")]
        public string? OtherPhone { get; set; }

        [StringLength(50, ErrorMessage = "Fax cannot exceed 50 characters")]
        public string? Fax { get; set; }

        [StringLength(40, ErrorMessage = "Mobile cannot exceed 40 characters")]
        public string? Mobile { get; set; }

        public int? AssistantId { get; set; }
        public int? AssistantPhone { get; set; }
        public int? ReportingTo { get; set; }

        [StringLength(100, ErrorMessage = "Skype Id cannot exceed 100 characters")]
        public string? SkypeId { get; set; }

        [StringLength(100, ErrorMessage = "Twitter Id cannot exceed 100 characters")]
        public string? TwitterId { get; set; }

        public int? EmployeeAddress { get; set; }
        public int? CityId { get; set; }
        public int? CustomerCompanyId { get; set; }
        public int? SourceId { get; set; }
        public int? CountryId { get; set; }

        [Required(ErrorMessage = "IsActive is required")]
        public bool IsActive { get; set; } = false;
    }
}
