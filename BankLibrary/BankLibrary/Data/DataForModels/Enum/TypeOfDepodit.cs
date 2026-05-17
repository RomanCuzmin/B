using System;
using System.Collections.Generic;
using System.Text;

namespace BankLibrary.Data.DataForModels.Enum
{
    public enum TypeOfDeposit
    {
        NoDepositsAndNoWithdraawals,
        NoDepositWithPartialWithdrawal,
        WithAndWithoutDeposits,
        WithReplenishmentAndPartialWithdrawal
    }
}
