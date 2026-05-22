using EmergencyDispatch.Models;

namespace EmergencyDispatch.Services
{
    public interface IDispatchService
    {
        Task<DispatchResult> ProcessDispatchAsync(DispatchRequest request);
    }

    public class DispatchService : IDispatchService
    {
        private readonly IResourceRepository      _repo;
        private readonly ILogger<DispatchService> _log;

        private const double LocalRadiusKm  = 50.0;
        private const double RegionRadiusKm = 400.0;

        public DispatchService(IResourceRepository repo, ILogger<DispatchService> log)
        { _repo = repo; _log = log; }

        // ── ENTRY POINT ───────────────────────────────────────────────────────
        public async Task<DispatchResult> ProcessDispatchAsync(DispatchRequest request)
        {
            await Task.Yield();

            var user = new GeoPoint { Lat = request.Latitude, Lng = request.Longitude };
            var result = new DispatchResult
            {
                DispatchId   = BuildId(),
                CaseType     = request.CaseType,
                Severity     = request.Severity,
                DispatchedAt = DateTime.UtcNow,
            };
            var log = result.AlgorithmLog;

            // ALGORITHM 1 — Haversine sort
            var sorted = _repo.GetAllCenters()
                .Select(c => (center: c, km: c.Location.DistanceTo(user)))
                .OrderBy(x => x.km)
                .ToList();
            log.Add($"[Haversine] {sorted.Count} centers sorted. Nearest: {sorted[0].center.Name} ({sorted[0].km:F1} km).");

            int unitsNeeded = request.Severity switch
            {
                SeverityLevel.Low      => 1,
                SeverityLevel.Medium   => 2,
                SeverityLevel.Critical => 3,
                _                      => 1
            };
            log.Add($"[Setup] Units needed: {unitsNeeded} ({request.Severity} severity, {request.CaseType} case).");

            // ALGORITHM 3 — Multi-unit dispatch
            var vehicleJobs = BuildVehicleJobs(request.CaseType, request.Severity);
            log.Add($"[MultiUnit] Vehicle jobs: {string.Join(", ", vehicleJobs)}.");

            foreach (var vType in vehicleJobs)
            {
                var unit = RunWaterfall(sorted, vType, user, log);
                if (unit != null)
                {
                    result.Units.Add(unit);
                    if (unit.IsCrossCity) result.IsCrossCity = true;
                }
            }

            result.IsMultiCenter = result.Units.Select(u => u.CenterName).Distinct().Count() > 1;
            log.Add($"[Result] {result.Units.Count}/{unitsNeeded} units assigned." +
                    (result.IsMultiCenter ? " Multi-center." : "") +
                    (result.IsCrossCity   ? " Cross-city pooling activated." : ""));

            // ALGORITHM 4 — Hospital routing
            if (request.CaseType is CaseType.Medical or CaseType.Accident)
            {
                var (hospital, rerouted) = FindHospital(user, request.SpecialNeed, log);
                result.AssignedHospital = hospital;
                result.HospitalRerouted = rerouted;
            }

            _log.LogInformation("Dispatch {Id} | {Case}/{Sev} | {Units} units | hospital: {H}",
                result.DispatchId, result.CaseType, result.Severity,
                result.Units.Count, result.AssignedHospital?.Name ?? "n/a");

            return result;
        }

        // ── ALGORITHM 2 — AVAILABILITY WATERFALL ─────────────────────────────
        private DispatchedUnit? RunWaterfall(
            List<(DispatchCenter center, double km)> sorted,
            VehicleType vType, GeoPoint user, List<string> log)
        {
            log.Add($"[Waterfall] Looking for {vType}...");

            // Phase A — local radius
            foreach (var (center, km) in sorted)
            {
                if (km > LocalRadiusKm) break;
                var vehicle = center.Vehicles.FirstOrDefault(v => v.Type == vType && v.IsAvailable);
                if (vehicle is null) { log.Add($"  {center.Name} ({km:F1} km) — no {vType} available."); continue; }
                vehicle.IsAvailable = false;
                log.Add($"  {center.Name} ({km:F1} km) — {vType} {vehicle.Id} ASSIGNED (local).");
                return new DispatchedUnit { VehicleId = vehicle.Id, Type = vType, CenterName = center.Name, City = center.City, DistanceKm = Math.Round(km, 1), IsCrossCity = false };
            }

            // Phase B — cross-city expansion
            log.Add($"  Local zone exhausted for {vType}. Expanding to {RegionRadiusKm} km (cross-city).");
            foreach (var (center, km) in sorted)
            {
                if (km <= LocalRadiusKm) continue;
                if (km > RegionRadiusKm) break;
                var vehicle = center.Vehicles.FirstOrDefault(v => v.Type == vType && v.IsAvailable);
                if (vehicle is null) { log.Add($"  {center.Name} ({km:F1} km, cross-city) — no {vType} available."); continue; }
                vehicle.IsAvailable = false;
                log.Add($"  {center.Name} ({km:F1} km) — {vType} {vehicle.Id} ASSIGNED (cross-city).");
                return new DispatchedUnit { VehicleId = vehicle.Id, Type = vType, CenterName = center.Name, City = center.City, DistanceKm = Math.Round(km, 1), IsCrossCity = true };
            }

            log.Add($"  WARNING: no {vType} found within {RegionRadiusKm} km.");
            return null;
        }

        // ── ALGORITHM 4 — SPECIALTY HOSPITAL ROUTING ─────────────────────────
        private (Hospital? hospital, bool rerouted) FindHospital(
            GeoPoint user, string? specialNeed, List<string> log)
        {
            log.Add($"[Hospital] Routing for specialNeed='{specialNeed ?? "General"}'.");
            var sorted = _repo.GetAllHospitals()
                .Select(h => (hospital: h, km: h.Location.DistanceTo(user)))
                .OrderBy(x => x.km).ToList();

            // Pass 1 — specialty match
            foreach (var (h, km) in sorted)
            {
                if (h.AvailableBeds <= 0) continue;
                bool ok = specialNeed switch
                {
                    "Trauma"    => h.HasTraumaUnit,
                    "Burn"      => h.HasBurnUnit,
                    "Cardiac"   => h.HasCardiacUnit,
                    "Pediatric" => h.HasPediatricUnit,
                    "Stroke"    => h.HasStrokeUnit,
                    _           => true
                };
                if (!ok) { log.Add($"  {h.Name} ({km:F1} km) — beds OK but no {specialNeed} unit."); continue; }
                h.AvailableBeds--;
                log.Add($"  {h.Name} ({km:F1} km) — ASSIGNED (beds: {h.AvailableBeds + 1}→{h.AvailableBeds}).");
                return (h, false);
            }

            // Pass 2 — fallback
            log.Add("  No specialty hospital found. Falling back to nearest with any bed.");
            foreach (var (h, km) in sorted)
            {
                if (h.AvailableBeds <= 0) continue;
                h.AvailableBeds--;
                log.Add($"  FALLBACK: {h.Name} ({km:F1} km) — assigned.");
                return (h, true);
            }

            log.Add("  WARNING: all hospitals at capacity.");
            return (null, false);
        }

        private static List<VehicleType> BuildVehicleJobs(CaseType caseType, SeverityLevel severity)
        {
            var jobs = caseType switch
            {
                CaseType.Medical           => new List<VehicleType> { VehicleType.Ambulance },
                CaseType.Fire              => new List<VehicleType> { VehicleType.FireTruck },
                CaseType.Accident          => new List<VehicleType> { VehicleType.Ambulance, VehicleType.RescueUnit },
                CaseType.GeneralAssistance => new List<VehicleType> { VehicleType.PoliceUnit },
                _                          => new List<VehicleType> { VehicleType.Ambulance }
            };
            if (severity == SeverityLevel.Critical)
            {
                jobs.Add(jobs[0]);
                if (caseType == CaseType.Fire) jobs.Add(VehicleType.HazmatUnit);
                if (caseType is CaseType.Medical or CaseType.Accident) jobs.Add(VehicleType.RescueUnit);
            }
            else if (severity == SeverityLevel.Medium)
                jobs.Add(jobs[0]);
            return jobs;
        }

        private static string BuildId() =>
            "TX-" + DateTime.UtcNow.ToString("yyMMdd-HHmmss") + "-" + Random.Shared.Next(100, 999);
    }
}
