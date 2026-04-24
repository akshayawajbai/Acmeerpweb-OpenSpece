using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Acme.Domain.Enums
{
    public enum FixedLedgerGroup
    {
        BankAccounts = 12,
        Cash = 13,
        FixedDeposit = 14,
        FixedAssets = 2
    }

    public enum TDSDefaultLedgers
    {
        DirectExpense = 8,
        SundryDebtors = 17,
        SunderyCreditors = 26,
        DutiesandTaxes = 24
    }
    public enum NatureIDs 
    {
        Income = 1,
        Expenses = 2,
        Assert = 3,
        Libilities = 4
    }
}
