using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Entities
{
    public class Ledger
    {
        public int? LedgerId { get; set; }
        public string? LedgerCode { get; set; }
        public string? LedgerName { get; set; }
        public string? DisplayLedgerName { get; set; }
        public int? GroupId { get; set; }
        public string? LedgerType { get; set; }
        public string? LedgerSubType { get; set; }
        public int? FdInvestmentTypeId { get; set; }
        public int? BankAccountId { get; set; }
        public int? CurCountryId { get; set; }
        public decimal? OpExchangeRate { get; set; }
        public int? IsCostCenter { get; set; }
        public int? IsTdsLedger { get; set; }
        public string? Notes { get; set; }
        public int? IsBankInterestLedger { get; set; }
        public int? IsBankFdPenaltyLedger { get; set; }
        public int? IsBankSbInterestLedger { get; set; }
        public int? IsBankCommissionLedger { get; set; }
        public int? SortId { get; set; }
        public int? Status { get; set; }
        public int? AccessFlag { get; set; }
        public DateTime? DateClosed { get; set; }
        public int? ClosedBy { get; set; }
        public int? IsBranchLedger { get; set; }
        public int? IsInkindLedger { get; set; }
        public int? IsDepreciationLedger { get; set; }
        public int? IsAssetGainLedger { get; set; }
        public int? IsAssetLossLedger { get; set; }
        public int? IsDisposalLedger { get; set; }
        public int? IsSubsidyLedger { get; set; }
        public int? IsGstLedgers { get; set; }
        public int? GstServiceType { get; set; }
        public string? GstHsnSacCode { get; set; }
        public int? BudgetGroupId { get; set; }
        public int? BudgetSubGroupId { get; set; }
    }
}
