using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Stokvel.Application.Abstractions;
using Stokvel.Application.Contributions;

namespace Stokvel.Web.Controllers;

[Authorize(Roles = "Owner")]
public class ContributionsController : Controller
{
    private readonly IContributionService _contributionService;
    private readonly IOwnerDirectory _ownerDirectory;

    public ContributionsController(IContributionService contributionService, IOwnerDirectory ownerDirectory)
    {
        _contributionService = contributionService;
        _ownerDirectory = ownerDirectory;
    }

    public async Task<IActionResult> Index(int? year, int? month,  Guid? ownerId)
    {
        List<ContributionDto> contributions;

        if (ownerId.HasValue && year.HasValue && month.HasValue)
        {
            contributions = await _contributionService
                .GetByOwnerAndMonthAsync(ownerId.Value, year.Value, month.Value);
        }
        else if (ownerId.HasValue)
        {
            contributions = await _contributionService
                .GetByOwnerAsync(ownerId.Value);
        }
        else if (year.HasValue && month.HasValue)
        {
            contributions = await _contributionService
                .GetByMonthAsync(year.Value, month.Value);
        }
        else
        {
            contributions = await _contributionService
                .GetAllAsync();
        }

        // Owners for the dropdown
        var owners = await _contributionService.GetOwnerTotalsAsync();

        ViewBag.Owners = owners;
        ViewBag.SelectedOwnerId = ownerId;
        ViewBag.SelectedYear = year;
        ViewBag.SelectedMonth = month;

        // Total of the records currently being displayed
        ViewBag.DisplayedTotal = contributions
            .Sum(c => c.ContributionAmount);

        // Overall stokvel total
        ViewBag.GrandTotal =
            await _contributionService.GetContributionTotalAsync();

        return View(contributions);
    }
    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var owners = await _ownerDirectory.GetAllOwnersAsync();

        var model = new CreateContributionViewModel
        {
            Owners = owners
        };

        return View(model);
        //return View(new CreateContributionDto());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateContributionViewModel model)
    {
        if (!ModelState.IsValid)
        {
            model.Owners = await _ownerDirectory.GetAllOwnersAsync();

            return View(model);
        }

        await _contributionService.AddContributionAsync(
            model.Contribution);

        return RedirectToAction(nameof(Index));
    }
}