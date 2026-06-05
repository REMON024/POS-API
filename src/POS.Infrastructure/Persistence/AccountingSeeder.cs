using Microsoft.EntityFrameworkCore;
using POS.Domain.Entities;
using POS.Shared.Enums;

namespace POS.Infrastructure.Persistence;

public static class AccountingSeeder
{
    public static async Task SeedChartOfAccountsAsync(AppDbContext db)
    {
        if (await db.ChartOfAccounts.AnyAsync()) return;

        var accounts = new List<ChartOfAccount>
        {
            // ── Assets (1xxx) ──────────────────────────────────────────
            new() { AccountCode = "1001", AccountName = "Cash in Hand",          AccountType = AccountType.Asset,     AccountSubType = AccountSubType.Cash,               IsSystemAccount = true },
            new() { AccountCode = "1002", AccountName = "Cash at Bank",           AccountType = AccountType.Asset,     AccountSubType = AccountSubType.Bank,               IsSystemAccount = true },
            new() { AccountCode = "1100", AccountName = "Accounts Receivable",    AccountType = AccountType.Asset,     AccountSubType = AccountSubType.AccountsReceivable, IsSystemAccount = true },
            new() { AccountCode = "1200", AccountName = "Inventory",              AccountType = AccountType.Asset,     AccountSubType = AccountSubType.Inventory,          IsSystemAccount = true },
            new() { AccountCode = "1300", AccountName = "Prepaid Expenses",       AccountType = AccountType.Asset,     AccountSubType = AccountSubType.PrepaidExpense,     IsSystemAccount = false },
            new() { AccountCode = "1500", AccountName = "Fixed Assets",           AccountType = AccountType.Asset,     AccountSubType = AccountSubType.FixedAsset,         IsSystemAccount = false },
            new() { AccountCode = "1510", AccountName = "Accumulated Depreciation", AccountType = AccountType.Asset,   AccountSubType = AccountSubType.AccumulatedDepreciation, IsSystemAccount = false },

            // ── Liabilities (2xxx) ─────────────────────────────────────
            new() { AccountCode = "2001", AccountName = "Accounts Payable",       AccountType = AccountType.Liability, AccountSubType = AccountSubType.AccountsPayable,   IsSystemAccount = true },
            new() { AccountCode = "2100", AccountName = "Tax Payable",            AccountType = AccountType.Liability, AccountSubType = AccountSubType.TaxPayable,        IsSystemAccount = true },
            new() { AccountCode = "2200", AccountName = "Customer Deposits",      AccountType = AccountType.Liability, AccountSubType = AccountSubType.UnearnedRevenue,   IsSystemAccount = false },
            new() { AccountCode = "2300", AccountName = "Loan Payable",           AccountType = AccountType.Liability, AccountSubType = AccountSubType.LoanPayable,       IsSystemAccount = false },

            // ── Equity (3xxx) ─────────────────────────────────────────
            new() { AccountCode = "3001", AccountName = "Owner's Equity",         AccountType = AccountType.Equity,    AccountSubType = AccountSubType.OwnersEquity,      IsSystemAccount = false },
            new() { AccountCode = "3100", AccountName = "Retained Earnings",      AccountType = AccountType.Equity,    AccountSubType = AccountSubType.RetainedEarnings,  IsSystemAccount = false },

            // ── Revenue (4xxx) ────────────────────────────────────────
            new() { AccountCode = "4001", AccountName = "Sales Revenue",          AccountType = AccountType.Revenue,   AccountSubType = AccountSubType.SalesRevenue,      IsSystemAccount = true },
            new() { AccountCode = "4002", AccountName = "Other Income",           AccountType = AccountType.Revenue,   AccountSubType = AccountSubType.OtherIncome,       IsSystemAccount = false },
            new() { AccountCode = "4100", AccountName = "Sales Discounts",        AccountType = AccountType.Revenue,   AccountSubType = AccountSubType.SalesDiscount,     IsSystemAccount = true },
            new() { AccountCode = "4200", AccountName = "Sales Returns",          AccountType = AccountType.Revenue,   AccountSubType = AccountSubType.SalesReturn,       IsSystemAccount = true },

            // ── Expenses (5xxx) ───────────────────────────────────────
            new() { AccountCode = "5001", AccountName = "Cost of Goods Sold",     AccountType = AccountType.Expense,   AccountSubType = AccountSubType.CostOfGoodsSold,   IsSystemAccount = true },
            new() { AccountCode = "5100", AccountName = "Salaries & Wages",       AccountType = AccountType.Expense,   AccountSubType = AccountSubType.Salaries,          IsSystemAccount = false },
            new() { AccountCode = "5200", AccountName = "Rent Expense",           AccountType = AccountType.Expense,   AccountSubType = AccountSubType.Rent,              IsSystemAccount = false },
            new() { AccountCode = "5300", AccountName = "Utilities Expense",      AccountType = AccountType.Expense,   AccountSubType = AccountSubType.Utilities,         IsSystemAccount = false },
            new() { AccountCode = "5400", AccountName = "Marketing & Advertising", AccountType = AccountType.Expense,  AccountSubType = AccountSubType.Marketing,         IsSystemAccount = false },
            new() { AccountCode = "5500", AccountName = "Depreciation Expense",   AccountType = AccountType.Expense,   AccountSubType = AccountSubType.Depreciation,      IsSystemAccount = false },
            new() { AccountCode = "5600", AccountName = "Miscellaneous Expenses", AccountType = AccountType.Expense,   AccountSubType = AccountSubType.Miscellaneous,     IsSystemAccount = false },
        };

        await db.ChartOfAccounts.AddRangeAsync(accounts);
        await db.SaveChangesAsync();
    }
}
