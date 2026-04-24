using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Entities
{
    public class InstiPreference
    {
        public int CustomerId { get; set; }
        public string? InstituteName { get; set; }
        public string? SocietyName { get; set; }
        public string? ContactPerson { get; set; }
        public string? Address { get; set; }
        public string? Place { get; set; }
        public string? State { get; set; }
        public int? CountryId { get; set; }
        public string? Pincode { get; set; }
        public string? Phone { get; set; }
        public string? Fax { get; set; }
        public string? Email { get; set; }
        public string? Url { get; set; }
        public string? RegNo { get; set; }
        public DateTime? RegDate { get; set; }
        public string? PermissionNo { get; set; }
        public DateTime? PermissionDate { get; set; }
        public string? A12No { get; set; }
        public string? PanNo { get; set; }
        public string? GirNo { get; set; }
        public string? TanNo { get; set; }
        public string? AssociationNature { get; set; }
        public int? Denomination { get; set; }
        public string? OtherAssociationNature { get; set; }
        public string? OtherDenomination { get; set; }
        public string? FcriNo { get; set; }
        public DateTime? FcriRegDate { get; set; }
        public string? EightyGNo { get; set; }
        public DateTime? EightyGNoRegDate { get; set; }
        public int? LedgerId { get; set; }
        public int? StateId { get; set; }
        public string? GstNo { get; set; }
    }
}
