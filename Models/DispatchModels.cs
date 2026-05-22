namespace EmergencyDispatch.Models
{
    // ── Enumerations ─────────────────────────────────────────────────────────
    public enum CaseType        { Medical, Fire, Accident, GeneralAssistance }
    public enum SeverityLevel   { Low, Medium, Critical }
    public enum VehicleType     { Ambulance, FireTruck, RescueUnit, PoliceUnit, HazmatUnit }
    public enum HospitalSpecialty { General, Trauma, Burn, Cardiac, Pediatric, Stroke }
 
    // ── Geo ──────────────────────────────────────────────────────────────────
    public class GeoPoint
    {
        public double Lat { get; init; }
        public double Lng { get; init; }
 
        /// <summary>Haversine distance in km — accurate on a sphere.</summary>
        public double DistanceTo(GeoPoint o)
        {
            const double R = 6371;
            double dLat = Rad(o.Lat - Lat);
            double dLng = Rad(o.Lng - Lng);
            double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2)
                     + Math.Cos(Rad(Lat)) * Math.Cos(Rad(o.Lat))
                     * Math.Sin(dLng / 2) * Math.Sin(dLng / 2);
            return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
        }
        private static double Rad(double d) => d * Math.PI / 180;
    }
 
    // ── Resource entities ────────────────────────────────────────────────────
    public class Vehicle
    {
        public string       Id          { get; init; } = string.Empty;
        public VehicleType  Type        { get; init; }
        public bool         IsAvailable { get; set;  }
        public string       CenterId    { get; init; } = string.Empty;
    }
 
    public class DispatchCenter
    {
        public string       Id       { get; init; } = string.Empty;
        public string       Name     { get; init; } = string.Empty;
        public string       City     { get; init; } = string.Empty;
        public string       County   { get; init; } = string.Empty;
        public GeoPoint     Location { get; init; } = new();
        public List<Vehicle> Vehicles { get; set; } = new();
    }
 
    public class Hospital
    {
        public string             Id             { get; init; } = string.Empty;
        public string             Name           { get; init; } = string.Empty;
        public string             City           { get; init; } = string.Empty;
        public string             County         { get; init; } = string.Empty;
        public GeoPoint           Location       { get; init; } = new();
        public int                AvailableBeds  { get; set;  }
        public bool               HasTraumaUnit  { get; init; }
        public bool               HasBurnUnit    { get; init; }
        public bool               HasCardiacUnit { get; init; }
        public bool               HasPediatricUnit { get; init; }
        public bool               HasStrokeUnit  { get; init; }
        public HospitalSpecialty  PrimarySpecialty { get; init; }
        public string             Phone          { get; init; } = string.Empty;
    }
 
    // ── Request / Result ─────────────────────────────────────────────────────
    public class DispatchRequest
    {
        public CaseType      CaseType    { get; set; }
        public SeverityLevel Severity    { get; set; }
        public double        Latitude    { get; set; }
        public double        Longitude   { get; set; }
        public string?       SpecialNeed { get; set; } // "Trauma"|"Burn"|"Cardiac"|"Pediatric"|"Stroke"
    }
 
    public class DispatchedUnit
    {
        public string      VehicleId   { get; set; } = string.Empty;
        public VehicleType Type        { get; set; }
        public string      CenterName  { get; set; } = string.Empty;
        public string      City        { get; set; } = string.Empty;
        public double      DistanceKm  { get; set; }
        public bool        IsCrossCity { get; set; }
    }
 
    public class DispatchResult
    {
        public string              DispatchId       { get; set; } = string.Empty;
        public CaseType            CaseType         { get; set; }
        public SeverityLevel       Severity         { get; set; }
        public DateTime            DispatchedAt     { get; set; }
        public List<DispatchedUnit> Units           { get; set; } = new();
        public Hospital?           AssignedHospital { get; set; }
        public bool                HospitalRerouted { get; set; }
        public bool                IsCrossCity      { get; set; }
        public bool                IsMultiCenter    { get; set; }
        public List<string>        AlgorithmLog     { get; set; } = new();
    }
}
