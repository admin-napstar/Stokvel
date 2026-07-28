using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stokvel.Application.Loans;

namespace Stokvel.Web.Controllers;

[Authorize(Roles = "Owner")]
public class LoansController : Controller
{
    private readonly ILoanService _loanService;

    public LoansController(ILoanService loanService)
    {
        _loanService = loanService;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var loans = await _loanService.GetAllAsync(ct);
        return View(loans);
    }

    [HttpGet]
    public IActionResult Create() => View("Edit", new LoanUpsertDto(null, string.Empty, null, null, 0, DateOnly.FromDateTime(DateTime.Today.AddDays(30))));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(LoanUpsertDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View("Edit", model);
        await _loanService.CreateAsync(model, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct)
    {
        var model = await _loanService.GetForEditAsync(id, ct);
        return model is null ? NotFound() : View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(LoanUpsertDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        await _loanService.UpdateAsync(model, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _loanService.DeleteAsync(id, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CapturePayment(Guid id, string? notes, CancellationToken ct)
    {
        await _loanService.CapturePaymentAsync(id, notes, ct);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ApprovePayment(Guid id, CancellationToken ct)
    {
        await _loanService.ApprovePaymentAsync(id, ct);
        return RedirectToAction(nameof(Index));
    }
}
