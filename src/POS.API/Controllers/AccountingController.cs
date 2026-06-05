using System.Security.Claims;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using POS.Application.DTOs.Accounting;
using POS.Application.Features.Accounting.Commands.CloseCashDrawer;
using POS.Application.Features.Accounting.Commands.CloseFiscalPeriod;
using POS.Application.Features.Accounting.Commands.CreateChartOfAccount;
using POS.Application.Features.Accounting.Commands.CreateFiscalPeriod;
using POS.Application.Features.Accounting.Commands.CreateJournalEntry;
using POS.Application.Features.Accounting.Commands.OpenCashDrawer;
using POS.Application.Features.Accounting.Commands.PaySupplierInvoice;
using POS.Application.Features.Accounting.Commands.PostJournalEntry;
using POS.Application.Features.Accounting.Commands.PostSaleJournalEntry;
using POS.Application.Features.Accounting.Commands.RecordCashDrawerTransaction;
using POS.Application.Features.Accounting.Commands.RecordExpense;
using POS.Application.Features.Accounting.Commands.RecordSupplierInvoice;
using POS.Application.Features.Accounting.Commands.ReverseJournalEntry;
using POS.Application.Features.Accounting.Queries.GetAccountsPayable;
using POS.Application.Features.Accounting.Queries.GetBalanceSheet;
using POS.Application.Features.Accounting.Queries.GetCashDrawerSession;
using POS.Application.Features.Accounting.Queries.GetChartOfAccounts;
using POS.Application.Features.Accounting.Queries.GetDailySalesSummary;
using POS.Application.Features.Accounting.Queries.GetFiscalPeriods;
using POS.Application.Features.Accounting.Queries.GetGeneralLedger;
using POS.Application.Features.Accounting.Queries.GetIncomeStatement;
using POS.Application.Features.Accounting.Queries.GetTaxReport;
using POS.Application.Features.Accounting.Queries.GetTrialBalance;

namespace POS.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public sealed class AccountingController(IMediator mediator) : ControllerBase
{
    private string CurrentUserId =>
        User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub") ?? string.Empty;

    // ── Chart of Accounts ─────────────────────────────────────────────────

    /// <summary>Get all chart of account entries.</summary>
    [HttpGet("accounts")]
    [ProducesResponseType(typeof(IReadOnlyList<ChartOfAccountDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetChartOfAccounts(
        [FromQuery] bool activeOnly = true,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetChartOfAccountsQuery(activeOnly), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Create a new account in the chart of accounts.</summary>
    [HttpPost("accounts")]
    [ProducesResponseType(typeof(ChartOfAccountDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateAccount(
        [FromBody] CreateChartOfAccountCommand command,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    // ── Fiscal Periods ────────────────────────────────────────────────────

    /// <summary>List all fiscal periods.</summary>
    [HttpGet("periods")]
    [ProducesResponseType(typeof(IReadOnlyList<FiscalPeriodDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetFiscalPeriods(CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetFiscalPeriodsQuery(), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Create a new fiscal period (year + month).</summary>
    [HttpPost("periods")]
    [ProducesResponseType(typeof(FiscalPeriodDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateFiscalPeriod(
        [FromBody] CreateFiscalPeriodCommand command,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    /// <summary>Close a fiscal period — blocks new journal entries.</summary>
    [HttpPost("periods/{periodId:guid}/close")]
    [ProducesResponseType(typeof(FiscalPeriodDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CloseFiscalPeriod(
        Guid periodId,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new CloseFiscalPeriodCommand(periodId, CurrentUserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    // ── Journal Entries ───────────────────────────────────────────────────

    /// <summary>Create a draft journal entry (double-entry bookkeeping).</summary>
    [HttpPost("journal-entries")]
    [ProducesResponseType(typeof(JournalEntryDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateJournalEntry(
        [FromBody] CreateJournalEntryRequest request,
        CancellationToken ct = default)
    {
        var command = new CreateJournalEntryCommand(
            request.FiscalPeriodId, request.Description, request.Reference,
            request.ReferenceId, CurrentUserId, request.Lines);

        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    /// <summary>Post a draft journal entry to the general ledger.</summary>
    [HttpPost("journal-entries/{entryId:guid}/post")]
    [ProducesResponseType(typeof(JournalEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostJournalEntry(
        Guid entryId,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new PostJournalEntryCommand(entryId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Reverse a posted journal entry with an offsetting entry.</summary>
    [HttpPost("journal-entries/{entryId:guid}/reverse")]
    [ProducesResponseType(typeof(JournalEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> ReverseJournalEntry(
        Guid entryId,
        [FromBody] ReverseRequest request,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new ReverseJournalEntryCommand(entryId, CurrentUserId, request.Reason), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Auto-post sale journal entries for a completed order.</summary>
    [HttpPost("journal-entries/post-sale/{orderId:guid}")]
    [ProducesResponseType(typeof(JournalEntryDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PostSaleJournalEntry(
        Guid orderId,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new PostSaleJournalEntryCommand(orderId, CurrentUserId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    // ── Financial Reports ─────────────────────────────────────────────────

    /// <summary>Trial balance for a fiscal period.</summary>
    [HttpGet("reports/trial-balance/{periodId:guid}")]
    [ProducesResponseType(typeof(TrialBalanceDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTrialBalance(Guid periodId, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetTrialBalanceQuery(periodId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Income statement (P&amp;L) for a fiscal period.</summary>
    [HttpGet("reports/income-statement/{periodId:guid}")]
    [ProducesResponseType(typeof(IncomeStatementDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetIncomeStatement(Guid periodId, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetIncomeStatementQuery(periodId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Balance sheet as of a given date.</summary>
    [HttpGet("reports/balance-sheet")]
    [ProducesResponseType(typeof(BalanceSheetDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetBalanceSheet(
        [FromQuery] DateTime asOf,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetBalanceSheetQuery(asOf), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>General ledger for a specific account and period.</summary>
    [HttpGet("reports/general-ledger")]
    [ProducesResponseType(typeof(GeneralLedgerDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetGeneralLedger(
        [FromQuery] Guid accountId,
        [FromQuery] Guid periodId,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetGeneralLedgerQuery(accountId, periodId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Daily sales summary with payment breakdown and hourly trends.</summary>
    [HttpGet("reports/daily-sales")]
    [ProducesResponseType(typeof(DailySalesSummaryDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetDailySalesSummary(
        [FromQuery] DateTime date,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetDailySalesSummaryQuery(date), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Tax collection report for a fiscal period.</summary>
    [HttpGet("reports/tax/{periodId:guid}")]
    [ProducesResponseType(typeof(TaxReportDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetTaxReport(Guid periodId, CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetTaxReportQuery(periodId), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    // ── Cash Drawer ───────────────────────────────────────────────────────

    /// <summary>Open a new cash drawer session for a counter.</summary>
    [HttpPost("cash-drawer/open")]
    [ProducesResponseType(typeof(CashDrawerSessionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> OpenCashDrawer(
        [FromBody] OpenCashDrawerCommand command,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    /// <summary>Get cash drawer session details with all transactions.</summary>
    [HttpGet("cash-drawer/{sessionId:guid}")]
    [ProducesResponseType(typeof(CashDrawerSessionDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCashDrawerSession(
        Guid sessionId,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetCashDrawerSessionQuery(sessionId), ct);
        return result.IsSuccess ? Ok(result.Value) : NotFound(new { error = result.Error });
    }

    /// <summary>Record a transaction against an open cash drawer session.</summary>
    [HttpPost("cash-drawer/{sessionId:guid}/transactions")]
    [ProducesResponseType(typeof(CashDrawerTransactionDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RecordCashDrawerTransaction(
        Guid sessionId,
        [FromBody] RecordCashDrawerTransactionCommand command,
        CancellationToken ct = default)
    {
        if (command.SessionId != sessionId)
            return BadRequest(new { error = "Session ID mismatch." });

        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    /// <summary>Close a cash drawer session and reconcile cash.</summary>
    [HttpPost("cash-drawer/{sessionId:guid}/close")]
    [ProducesResponseType(typeof(CashDrawerSessionDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CloseCashDrawer(
        Guid sessionId,
        [FromBody] CloseCashDrawerRequest request,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(
            new CloseCashDrawerCommand(sessionId, request.ActualClosingBalance, request.Notes), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    // ── Expenses ──────────────────────────────────────────────────────────

    /// <summary>Record a business expense for a fiscal period.</summary>
    [HttpPost("expenses")]
    [ProducesResponseType(typeof(ExpenseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RecordExpense(
        [FromBody] RecordExpenseRequest request,
        CancellationToken ct = default)
    {
        var command = new RecordExpenseCommand(
            request.FiscalPeriodId, request.Category, request.Description,
            request.Amount, request.ReceiptUrl, CurrentUserId, request.PaidAt);

        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    // ── Accounts Payable ──────────────────────────────────────────────────

    /// <summary>List outstanding supplier invoices (accounts payable).</summary>
    [HttpGet("accounts-payable")]
    [ProducesResponseType(typeof(IReadOnlyList<SupplierInvoiceDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAccountsPayable(
        [FromQuery] bool overdueOnly = false,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetAccountsPayableQuery(overdueOnly), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }

    /// <summary>Record a supplier invoice against a purchase order.</summary>
    [HttpPost("accounts-payable/invoices")]
    [ProducesResponseType(typeof(SupplierInvoiceDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RecordSupplierInvoice(
        [FromBody] RecordSupplierInvoiceCommand command,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(command, ct);
        return result.IsSuccess
            ? StatusCode(StatusCodes.Status201Created, result.Value)
            : BadRequest(new { error = result.Error });
    }

    /// <summary>Record a payment against a supplier invoice.</summary>
    [HttpPost("accounts-payable/invoices/{invoiceId:guid}/pay")]
    [ProducesResponseType(typeof(SupplierInvoiceDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> PaySupplierInvoice(
        Guid invoiceId,
        [FromBody] PayRequest request,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new PaySupplierInvoiceCommand(invoiceId, request.Amount), ct);
        return result.IsSuccess ? Ok(result.Value) : BadRequest(new { error = result.Error });
    }
}

// ── Request body records ─────────────────────────────────────────────────────

public sealed record CreateJournalEntryRequest(
    Guid                            FiscalPeriodId,
    string                          Description,
    string?                         Reference,
    Guid?                           ReferenceId,
    IReadOnlyList<JournalLineInput> Lines);

public sealed record ReverseRequest(string Reason);
public sealed record CloseCashDrawerRequest(decimal ActualClosingBalance, string? Notes);
public sealed record PayRequest(decimal Amount);

public sealed record RecordExpenseRequest(
    Guid            FiscalPeriodId,
    POS.Shared.Enums.ExpenseCategory Category,
    string          Description,
    decimal         Amount,
    string?         ReceiptUrl,
    DateTime        PaidAt);
