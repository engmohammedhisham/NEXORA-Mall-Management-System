using Mall_Mangement_System.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Data.SqlClient;
namespace Mall_Mangement_System.Pages.Admin;
public class FinanceModel : PageModel
{
    private readonly FinanceDatabase _database;

    public FinanceModel(FinanceDatabase database)
    {
        _database = database;
    }

    public List<FinanceInvoiceItem> Invoices { get; private set; } = new();
    public List<FinancePaymentItem> Payments { get; private set; } = new();
    public List<FinanceUtilityItem> UtilityReadings { get; private set; } = new();

    public List<FinanceLeaseOption> ActiveLeases { get; private set; } = new();
    public List<FinanceInvoiceOption> PaymentInvoiceOptions { get; private set; } = new();
    public List<FinanceInvoiceOption> ReadingInvoiceOptions { get; private set; } = new();

    public bool ShowInvoiceForm { get; private set; }
    public bool ShowPaymentForm { get; private set; }
    public bool ShowReadingForm { get; private set; }

    public decimal TotalCollected => Invoices.Sum(x => x.PaidAmount);
    public decimal OutstandingAmount => Invoices.Sum(x => x.Balance);

    public decimal OverdueAmount => Invoices
        .Where(x => x.Status == "Overdue")
        .Sum(x => x.Balance);

    public int PendingInvoiceCount => Invoices.Count(x => x.Status != "Paid");

    [BindProperty]
    public FinanceInvoiceInput InvoiceInput { get; set; } = new();

    [BindProperty]
    public FinancePaymentInput PaymentInput { get; set; } = new();

    [BindProperty]
    public FinanceUtilityInput UtilityInput { get; set; } = new();

    public void OnGet()
    {
        LoadData();
    }
    public IActionResult OnPostGenerateInvoice()
    {
        if (InvoiceInput.LeaseId <= 0)
            ModelState.AddModelError("", "Select a lease contract.");

        if (InvoiceInput.BillingMonth == default)
            ModelState.AddModelError("", "Select a billing month.");

        if (InvoiceInput.UtilityAmount < 0)
            ModelState.AddModelError("", "Utility amount cannot be negative.");

        if (InvoiceInput.BillingMonth != default &&
            InvoiceInput.DueDate.Date <
            new DateTime(InvoiceInput.BillingMonth.Year,
                        InvoiceInput.BillingMonth.Month, 1))
            ModelState.AddModelError("", "Invalid invoice due date.");

        if (!ModelState.IsValid)
            return ReturnPage("invoice");

        try
        {
            _database.GenerateInvoice(InvoiceInput);

            TempData["SuccessMessage"] = "Invoice generated successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "Database error while generating the invoice.");
        }

        return ReturnPage("invoice");
    }

    public IActionResult OnPostRecordPayment()
    {
        if (PaymentInput.InvoiceId <= 0)
            ModelState.AddModelError("", "Select an invoice.");

        if (PaymentInput.Amount <= 0)
            ModelState.AddModelError("", "Enter a valid payment amount.");

        if (PaymentInput.PaymentDate == default ||
            PaymentInput.PaymentDate.Date > DateTime.Today)
            ModelState.AddModelError("", "Select a valid payment date.");

        if (!ModelState.IsValid)
            return ReturnPage("payment");

        try
        {
            _database.RecordPayment(PaymentInput);

            TempData["SuccessMessage"] = "Payment recorded successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "Database error while recording payment. Check the transaction reference.");
        }

        return ReturnPage("payment");
    }
    public IActionResult OnPostAddUtilityReading()
    {
        if (UtilityInput.InvoiceId <= 0)
            ModelState.AddModelError("", "Select an invoice.");

        if (UtilityInput.PreviousReading < 0 ||
            UtilityInput.CurrentReading < UtilityInput.PreviousReading)
            ModelState.AddModelError("", "Current reading cannot be lower than previous reading.");

        if (UtilityInput.ReadingDate == default ||
            UtilityInput.ReadingDate.Date > DateTime.Today)
            ModelState.AddModelError("", "Select a valid reading date.");

        if (!ModelState.IsValid)
            return ReturnPage("reading");

        try
        {
            _database.AddUtilityReading(UtilityInput);

            TempData["SuccessMessage"] = "Utility reading added successfully.";
            return RedirectToPage();
        }
        catch (InvalidOperationException ex)
        {
            ModelState.AddModelError("", ex.Message);
        }
        catch (SqlException)
        {
            ModelState.AddModelError("", "Database error while saving utility reading.");
        }

        return ReturnPage("reading");
    }

    private IActionResult ReturnPage(string form)
    {
        ShowInvoiceForm = form == "invoice";
        ShowPaymentForm = form == "payment";
        ShowReadingForm = form == "reading";

        LoadData();
        return Page();
    }

    private void LoadData()
    {
        Invoices = _database.GetInvoices();
        Payments = _database.GetPayments();
        UtilityReadings = _database.GetUtilityReadings();

        ActiveLeases = _database.GetActiveLeases();

        PaymentInvoiceOptions = _database.GetInvoiceOptions(true);
        ReadingInvoiceOptions = _database.GetInvoiceOptions(false);
    }
}
