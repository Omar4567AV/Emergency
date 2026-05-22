using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;

namespace EmergencyDispatch.Pages.Dispatch
{
    public record UnitDto(
        string VehicleId, string Type, string CenterName,
        string City, double DistanceKm, bool IsCrossCity);

    public class ConfirmationModel : PageModel
    {
        public string   DispatchId       { get; private set; } = string.Empty;
        public string   CaseType         { get; private set; } = string.Empty;
        public string   Severity         { get; private set; } = string.Empty;
        public DateTime DispatchedAt     { get; private set; }
        public bool     IsMultiCenter    { get; private set; }
        public bool     IsCrossCity      { get; private set; }
        public bool     HospitalRerouted { get; private set; }
        public string?  HospitalName     { get; private set; }
        public string?  HospitalCity     { get; private set; }
        public string?  HospitalPhone    { get; private set; }
        public List<UnitDto>    Units        { get; private set; } = new();
        public List<string>     AlgorithmLog { get; private set; } = new();

        public IActionResult OnGet()
        {
            if (TempData["DispatchId"] is not string id) return RedirectToPage("Index");

            DispatchId       = id;
            CaseType         = TempData["CaseType"]?.ToString()     ?? string.Empty;
            Severity         = TempData["Severity"]?.ToString()     ?? string.Empty;
            IsMultiCenter    = bool.TryParse(TempData["IsMultiCenter"]?.ToString(),    out var mc) && mc;
            IsCrossCity      = bool.TryParse(TempData["IsCrossCity"]?.ToString(),      out var cc) && cc;
            HospitalRerouted = bool.TryParse(TempData["HospitalRerouted"]?.ToString(), out var hr) && hr;
            HospitalName     = TempData["HospitalName"]?.ToString();
            HospitalCity     = TempData["HospitalCity"]?.ToString();
            HospitalPhone    = TempData["HospitalPhone"]?.ToString();

            if (DateTime.TryParse(TempData["DispatchedAt"]?.ToString(), out var dt))
                DispatchedAt = dt;

            var unitsJson = TempData["Units"]?.ToString();
            if (!string.IsNullOrEmpty(unitsJson))
                Units = JsonSerializer.Deserialize<List<UnitDto>>(unitsJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true }) ?? new();

            var logJson = TempData["AlgorithmLog"]?.ToString();
            if (!string.IsNullOrEmpty(logJson))
                AlgorithmLog = JsonSerializer.Deserialize<List<string>>(logJson) ?? new();

            return Page();
        }
    }
}
