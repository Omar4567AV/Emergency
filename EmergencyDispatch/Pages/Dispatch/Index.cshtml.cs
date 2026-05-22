using EmergencyDispatch.Models;
using EmergencyDispatch.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace EmergencyDispatch.Pages.Dispatch
{
    public class IndexModel : PageModel
    {
        private readonly IDispatchService _svc;
        public IndexModel(IDispatchService svc) => _svc = svc;

        [BindProperty] public string? SelectedCase     { get; set; }
        [BindProperty] public string? SelectedSeverity { get; set; }
        [BindProperty] public double  Latitude         { get; set; }
        [BindProperty] public double  Longitude        { get; set; }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrEmpty(SelectedCase))
                ModelState.AddModelError(nameof(SelectedCase), "Please select a case type.");
            if (string.IsNullOrEmpty(SelectedSeverity))
                ModelState.AddModelError(nameof(SelectedSeverity), "Please select an urgency level.");
            if (!ModelState.IsValid) return Page();

            if (!Enum.TryParse<CaseType>(SelectedCase, out var caseType) ||
                !Enum.TryParse<SeverityLevel>(SelectedSeverity, out var severity))
            {
                ModelState.AddModelError(string.Empty, "Invalid selection.");
                return Page();
            }

            var result = await _svc.ProcessDispatchAsync(new DispatchRequest
            {
                CaseType     = caseType,
                Severity     = severity,
                Latitude     = Latitude,
                Longitude    = Longitude
            });

            TempData["DispatchId"]       = result.DispatchId;
            TempData["CaseType"]         = result.CaseType.ToString();
            TempData["Severity"]         = result.Severity.ToString();
            TempData["DispatchedAt"]     = result.DispatchedAt.ToString("o");
            TempData["IsMultiCenter"]    = result.IsMultiCenter.ToString();
            TempData["IsCrossCity"]      = result.IsCrossCity.ToString();
            TempData["HospitalRerouted"] = result.HospitalRerouted.ToString();
            TempData["HospitalName"]     = result.AssignedHospital?.Name;
            TempData["HospitalCity"]     = result.AssignedHospital?.City;
            TempData["HospitalPhone"]    = result.AssignedHospital?.Phone;
            TempData["Units"]            = JsonSerializer.Serialize(
                result.Units.Select(u => new UnitDto(
                    u.VehicleId, u.Type.ToString(), u.CenterName, u.City,
                    u.DistanceKm, u.IsCrossCity)));
            TempData["AlgorithmLog"]     = JsonSerializer.Serialize(result.AlgorithmLog);

            return RedirectToPage("Confirmation");
        }
    }
}
