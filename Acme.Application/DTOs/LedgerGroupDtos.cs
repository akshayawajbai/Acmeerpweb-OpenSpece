namespace Acme.Application.DTOs
{
    public class LedgerGroupCreateRequestDto
    {
        public string? GroupCode { get; set; }
        public string? LedgerGroup { get; set; }
        public string? DisplayLedgerGroup { get; set; }
        public int? ParentGroupId { get; set; }
        public int? NatureId { get; set; }
        public int? MainGroupId { get; set; }
        public int? ImageId { get; set; }
        public int? SortOrder { get; set; }
    }

    public class LedgerGroupUpdateRequestDto : LedgerGroupCreateRequestDto
    {
        public int? GroupId { get; set; }
    }

    public class LedgerGroupResponseDto
    {
        public int? GroupId { get; set; }
        public string? GroupCode { get; set; }
        public string? LedgerGroup { get; set; }
        public string? DisplayLedgerGroup { get; set; }
        public int? ParentGroupId { get; set; }
        public int? NatureId { get; set; }
        public int? MainGroupId { get; set; }
        public int? ImageId { get; set; }
        public int? SortOrder { get; set; }
    }

    public class LedgerGroupListItemDto
    {
        public int? GroupId { get; set; }
        public string? LedgerGroup { get; set; }
        public int? ParentGroupId { get; set; }
        public int? ImageId { get; set; }
    }
}
