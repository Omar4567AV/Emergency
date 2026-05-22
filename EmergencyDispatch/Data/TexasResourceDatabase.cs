using EmergencyDispatch.Models;
 
namespace EmergencyDispatch.Data
{
    /// <summary>
    /// Texas emergency resource database.
    /// 20 dispatch centers across major metro areas + 25 hospitals.
    /// All coordinates are real GPS locations.
    /// Replace AvailableBeds and IsAvailable with real-time DB queries in production.
    /// </summary>
    public static class TexasResourceDatabase
    {
        // ── DISPATCH CENTERS ────────────────────────────────────────────────
        public static List<DispatchCenter> GetCenters() => new()
        {
            // ── Houston Metro ──────────────────────────────────────────
            new() {
                Id="TX-C01", Name="Houston Station 1 — Downtown",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7604, Lng=-95.3698},
                Vehicles=new(){
                    new(){Id="H101",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C01"},
                    new(){Id="H102",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C01"},
                    new(){Id="H103",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C01"},
                    new(){Id="H104",Type=VehicleType.RescueUnit, IsAvailable=false,CenterId="TX-C01"},
                    new(){Id="H105",Type=VehicleType.HazmatUnit, IsAvailable=true, CenterId="TX-C01"},
                }
            },
            new() {
                Id="TX-C02", Name="Houston Station 2 — Midtown",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7371, Lng=-95.3795},
                Vehicles=new(){
                    new(){Id="H201",Type=VehicleType.Ambulance,  IsAvailable=false,CenterId="TX-C02"},
                    new(){Id="H202",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C02"},
                    new(){Id="H203",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C02"},
                    new(){Id="H204",Type=VehicleType.PoliceUnit, IsAvailable=true, CenterId="TX-C02"},
                }
            },
            new() {
                Id="TX-C03", Name="Houston Station 3 — West",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7490, Lng=-95.5091},
                Vehicles=new(){
                    new(){Id="H301",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C03"},
                    new(){Id="H302",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C03"},
                    new(){Id="H303",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C03"},
                }
            },
            new() {
                Id="TX-C04", Name="Pasadena EMS Station",
                City="Pasadena", County="Harris",
                Location=new(){Lat=29.6911, Lng=-95.2091},
                Vehicles=new(){
                    new(){Id="P401",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C04"},
                    new(){Id="P402",Type=VehicleType.Ambulance,  IsAvailable=false,CenterId="TX-C04"},
                    new(){Id="P403",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C04"},
                }
            },
            new() {
                Id="TX-C05", Name="The Woodlands Fire Station",
                City="The Woodlands", County="Montgomery",
                Location=new(){Lat=30.1658, Lng=-95.4613},
                Vehicles=new(){
                    new(){Id="W501",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C05"},
                    new(){Id="W502",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C05"},
                    new(){Id="W503",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C05"},
                }
            },
 
            // ── Dallas Metro ───────────────────────────────────────────
            new() {
                Id="TX-C06", Name="Dallas Station 1 — Downtown",
                City="Dallas", County="Dallas",
                Location=new(){Lat=32.7767, Lng=-96.7970},
                Vehicles=new(){
                    new(){Id="D601",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C06"},
                    new(){Id="D602",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C06"},
                    new(){Id="D603",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C06"},
                    new(){Id="D604",Type=VehicleType.HazmatUnit, IsAvailable=true, CenterId="TX-C06"},
                    new(){Id="D605",Type=VehicleType.PoliceUnit, IsAvailable=true, CenterId="TX-C06"},
                }
            },
            new() {
                Id="TX-C07", Name="Dallas Station 2 — North",
                City="Dallas", County="Dallas",
                Location=new(){Lat=32.8998, Lng=-96.7669},
                Vehicles=new(){
                    new(){Id="D701",Type=VehicleType.Ambulance,  IsAvailable=false,CenterId="TX-C07"},
                    new(){Id="D702",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C07"},
                    new(){Id="D703",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C07"},
                }
            },
            new() {
                Id="TX-C08", Name="Fort Worth Station 1",
                City="Fort Worth", County="Tarrant",
                Location=new(){Lat=32.7555, Lng=-97.3308},
                Vehicles=new(){
                    new(){Id="F801",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C08"},
                    new(){Id="F802",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C08"},
                    new(){Id="F803",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C08"},
                    new(){Id="F804",Type=VehicleType.RescueUnit, IsAvailable=false,CenterId="TX-C08"},
                }
            },
            new() {
                Id="TX-C09", Name="Arlington EMS Center",
                City="Arlington", County="Tarrant",
                Location=new(){Lat=32.7357, Lng=-97.1081},
                Vehicles=new(){
                    new(){Id="A901",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C09"},
                    new(){Id="A902",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C09"},
                    new(){Id="A903",Type=VehicleType.PoliceUnit, IsAvailable=true, CenterId="TX-C09"},
                }
            },
 
            // ── San Antonio ────────────────────────────────────────────
            new() {
                Id="TX-C10", Name="San Antonio Station 1 — Downtown",
                City="San Antonio", County="Bexar",
                Location=new(){Lat=29.4241, Lng=-98.4936},
                Vehicles=new(){
                    new(){Id="S001",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C10"},
                    new(){Id="S002",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C10"},
                    new(){Id="S003",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C10"},
                    new(){Id="S004",Type=VehicleType.HazmatUnit, IsAvailable=true, CenterId="TX-C10"},
                }
            },
            new() {
                Id="TX-C11", Name="San Antonio Station 2 — North",
                City="San Antonio", County="Bexar",
                Location=new(){Lat=29.5592, Lng=-98.4733},
                Vehicles=new(){
                    new(){Id="S101",Type=VehicleType.Ambulance,  IsAvailable=false,CenterId="TX-C11"},
                    new(){Id="S102",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C11"},
                    new(){Id="S103",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C11"},
                }
            },
 
            // ── Austin ─────────────────────────────────────────────────
            new() {
                Id="TX-C12", Name="Austin Station 1 — Downtown",
                City="Austin", County="Travis",
                Location=new(){Lat=30.2672, Lng=-97.7431},
                Vehicles=new(){
                    new(){Id="AU01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C12"},
                    new(){Id="AU02",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C12"},
                    new(){Id="AU03",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C12"},
                    new(){Id="AU04",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C12"},
                }
            },
            new() {
                Id="TX-C13", Name="Austin Station 2 — South",
                City="Austin", County="Travis",
                Location=new(){Lat=30.2000, Lng=-97.7700},
                Vehicles=new(){
                    new(){Id="AU11",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C13"},
                    new(){Id="AU12",Type=VehicleType.FireTruck,  IsAvailable=false,CenterId="TX-C13"},
                    new(){Id="AU13",Type=VehicleType.PoliceUnit, IsAvailable=true, CenterId="TX-C13"},
                }
            },
 
            // ── El Paso ────────────────────────────────────────────────
            new() {
                Id="TX-C14", Name="El Paso Station 1 — Central",
                City="El Paso", County="El Paso",
                Location=new(){Lat=31.7619, Lng=-106.4850},
                Vehicles=new(){
                    new(){Id="EP01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C14"},
                    new(){Id="EP02",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C14"},
                    new(){Id="EP03",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C14"},
                }
            },
 
            // ── Lubbock ────────────────────────────────────────────────
            new() {
                Id="TX-C15", Name="Lubbock EMS Station",
                City="Lubbock", County="Lubbock",
                Location=new(){Lat=33.5779, Lng=-101.8552},
                Vehicles=new(){
                    new(){Id="LB01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C15"},
                    new(){Id="LB02",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C15"},
                }
            },
 
            // ── Corpus Christi ─────────────────────────────────────────
            new() {
                Id="TX-C16", Name="Corpus Christi Station 1",
                City="Corpus Christi", County="Nueces",
                Location=new(){Lat=27.8006, Lng=-97.3964},
                Vehicles=new(){
                    new(){Id="CC01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C16"},
                    new(){Id="CC02",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C16"},
                    new(){Id="CC03",Type=VehicleType.HazmatUnit, IsAvailable=true, CenterId="TX-C16"},
                }
            },
 
            // ── Amarillo ───────────────────────────────────────────────
            new() {
                Id="TX-C17", Name="Amarillo EMS Station",
                City="Amarillo", County="Potter",
                Location=new(){Lat=35.2220, Lng=-101.8313},
                Vehicles=new(){
                    new(){Id="AM01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C17"},
                    new(){Id="AM02",Type=VehicleType.FireTruck,  IsAvailable=false,CenterId="TX-C17"},
                }
            },
 
            // ── Waco ───────────────────────────────────────────────────
            new() {
                Id="TX-C18", Name="Waco Station 1",
                City="Waco", County="McLennan",
                Location=new(){Lat=31.5493, Lng=-97.1467},
                Vehicles=new(){
                    new(){Id="WA01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C18"},
                    new(){Id="WA02",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C18"},
                    new(){Id="WA03",Type=VehicleType.RescueUnit, IsAvailable=true, CenterId="TX-C18"},
                }
            },
 
            // ── Laredo ─────────────────────────────────────────────────
            new() {
                Id="TX-C19", Name="Laredo EMS Station",
                City="Laredo", County="Webb",
                Location=new(){Lat=27.5064, Lng=-99.5075},
                Vehicles=new(){
                    new(){Id="LA01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C19"},
                    new(){Id="LA02",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C19"},
                }
            },
 
            // ── Midland ────────────────────────────────────────────────
            new() {
                Id="TX-C20", Name="Midland Station 1",
                City="Midland", County="Midland",
                Location=new(){Lat=31.9974, Lng=-102.0779},
                Vehicles=new(){
                    new(){Id="MI01",Type=VehicleType.Ambulance,  IsAvailable=true, CenterId="TX-C20"},
                    new(){Id="MI02",Type=VehicleType.FireTruck,  IsAvailable=true, CenterId="TX-C20"},
                    new(){Id="MI03",Type=VehicleType.HazmatUnit, IsAvailable=true, CenterId="TX-C20"},
                }
            },
        };
 
        // ── HOSPITALS ────────────────────────────────────────────────────────
        public static List<Hospital> GetHospitals() => new()
        {
            // ── Houston ────────────────────────────────────────────────
            new(){
                Id="TX-H01", Name="Memorial Hermann — Texas Medical Center",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7060, Lng=-95.4010},
                AvailableBeds=28, HasTraumaUnit=true,  HasBurnUnit=true,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="713-704-4000"
            },
            new(){
                Id="TX-H02", Name="Houston Methodist Hospital",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7101, Lng=-95.3997},
                AvailableBeds=15, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Cardiac,
                Phone="713-790-3311"
            },
            new(){
                Id="TX-H03", Name="Ben Taub General Hospital",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7072, Lng=-95.3983},
                AvailableBeds=8,  HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.General,
                Phone="713-873-2000"
            },
            new(){
                Id="TX-H04", Name="Shriners Hospital for Children — Galveston (Burn)",
                City="Galveston", County="Galveston",
                Location=new(){Lat=29.2960, Lng=-94.7977},
                AvailableBeds=6,  HasTraumaUnit=false, HasBurnUnit=true,
                HasCardiacUnit=false, HasPediatricUnit=true, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.Burn,
                Phone="409-770-6600"
            },
            new(){
                Id="TX-H05", Name="Texas Children's Hospital",
                City="Houston", County="Harris",
                Location=new(){Lat=29.7070, Lng=-95.4010},
                AvailableBeds=20, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.Pediatric,
                Phone="832-824-1000"
            },
 
            // ── Dallas ─────────────────────────────────────────────────
            new(){
                Id="TX-H06", Name="Parkland Memorial Hospital",
                City="Dallas", County="Dallas",
                Location=new(){Lat=32.8125, Lng=-96.8415},
                AvailableBeds=18, HasTraumaUnit=true,  HasBurnUnit=true,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="214-590-8000"
            },
            new(){
                Id="TX-H07", Name="UT Southwestern Medical Center",
                City="Dallas", County="Dallas",
                Location=new(){Lat=32.8128, Lng=-96.8415},
                AvailableBeds=12, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Stroke,
                Phone="214-648-3111"
            },
            new(){
                Id="TX-H08", Name="Children's Medical Center Dallas",
                City="Dallas", County="Dallas",
                Location=new(){Lat=32.8130, Lng=-96.8385},
                AvailableBeds=10, HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.Pediatric,
                Phone="214-456-7000"
            },
            new(){
                Id="TX-H09", Name="Baylor Scott & White — Grapevine",
                City="Grapevine", County="Tarrant",
                Location=new(){Lat=32.9343, Lng=-97.0780},
                AvailableBeds=14, HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Cardiac,
                Phone="817-329-2500"
            },
 
            // ── Fort Worth ─────────────────────────────────────────────
            new(){
                Id="TX-H10", Name="JPS Health Network — Fort Worth",
                City="Fort Worth", County="Tarrant",
                Location=new(){Lat=32.7391, Lng=-97.3483},
                AvailableBeds=9,  HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="817-921-3431"
            },
 
            // ── San Antonio ────────────────────────────────────────────
            new(){
                Id="TX-H11", Name="University Health San Antonio",
                City="San Antonio", County="Bexar",
                Location=new(){Lat=29.5001, Lng=-98.5691},
                AvailableBeds=22, HasTraumaUnit=true,  HasBurnUnit=true,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="210-358-4000"
            },
            new(){
                Id="TX-H12", Name="Baptist Medical Center San Antonio",
                City="San Antonio", County="Bexar",
                Location=new(){Lat=29.5219, Lng=-98.4885},
                AvailableBeds=11, HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Cardiac,
                Phone="210-297-7000"
            },
            new(){
                Id="TX-H13", Name="Brooke Army Medical Center",
                City="San Antonio", County="Bexar",
                Location=new(){Lat=29.5082, Lng=-98.4417},
                AvailableBeds=7,  HasTraumaUnit=true,  HasBurnUnit=true,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.Burn,
                Phone="210-916-4141"
            },
 
            // ── Austin ─────────────────────────────────────────────────
            new(){
                Id="TX-H14", Name="Dell Seton Medical Center — Austin",
                City="Austin", County="Travis",
                Location=new(){Lat=30.2792, Lng=-97.7355},
                AvailableBeds=16, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="512-324-7000"
            },
            new(){
                Id="TX-H15", Name="St. David's Medical Center — Austin",
                City="Austin", County="Travis",
                Location=new(){Lat=30.2867, Lng=-97.7203},
                AvailableBeds=9,  HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Cardiac,
                Phone="512-476-7111"
            },
 
            // ── El Paso ────────────────────────────────────────────────
            new(){
                Id="TX-H16", Name="University Medical Center — El Paso",
                City="El Paso", County="El Paso",
                Location=new(){Lat=31.7780, Lng=-106.5035},
                AvailableBeds=13, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=true, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="915-521-7602"
            },
 
            // ── Lubbock ────────────────────────────────────────────────
            new(){
                Id="TX-H17", Name="University Medical Center — Lubbock",
                City="Lubbock", County="Lubbock",
                Location=new(){Lat=33.5745, Lng=-101.8877},
                AvailableBeds=10, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="806-775-8200"
            },
 
            // ── Corpus Christi ─────────────────────────────────────────
            new(){
                Id="TX-H18", Name="Christus Spohn Hospital Corpus Christi",
                City="Corpus Christi", County="Nueces",
                Location=new(){Lat=27.7963, Lng=-97.4064},
                AvailableBeds=8,  HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.General,
                Phone="361-902-4000"
            },
 
            // ── Amarillo ───────────────────────────────────────────────
            new(){
                Id="TX-H19", Name="BSW — Amarillo",
                City="Amarillo", County="Potter",
                Location=new(){Lat=35.1979, Lng=-101.8527},
                AvailableBeds=5,  HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.Cardiac,
                Phone="806-212-2000"
            },
 
            // ── Waco ───────────────────────────────────────────────────
            new(){
                Id="TX-H20", Name="Ascension Providence Hospital — Waco",
                City="Waco", County="McLennan",
                Location=new(){Lat=31.5631, Lng=-97.1440},
                AvailableBeds=7,  HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.General,
                Phone="254-751-4000"
            },
 
            // ── Laredo ─────────────────────────────────────────────────
            new(){
                Id="TX-H21", Name="Laredo Medical Center",
                City="Laredo", County="Webb",
                Location=new(){Lat=27.5231, Lng=-99.5015},
                AvailableBeds=6,  HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=false,
                PrimarySpecialty=HospitalSpecialty.General,
                Phone="956-796-5000"
            },
 
            // ── Midland ────────────────────────────────────────────────
            new(){
                Id="TX-H22", Name="Midland Memorial Hospital",
                City="Midland", County="Midland",
                Location=new(){Lat=31.9960, Lng=-102.1041},
                AvailableBeds=9,  HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.General,
                Phone="432-221-1111"
            },
 
            // ── San Angelo ─────────────────────────────────────────────
            new(){
                Id="TX-H23", Name="Shannon Medical Center",
                City="San Angelo", County="Tom Green",
                Location=new(){Lat=31.4638, Lng=-100.4370},
                AvailableBeds=11, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="325-653-6741"
            },
 
            // ── Abilene ────────────────────────────────────────────────
            new(){
                Id="TX-H24", Name="Hendrick Medical Center",
                City="Abilene", County="Taylor",
                Location=new(){Lat=32.4487, Lng=-99.7520},
                AvailableBeds=8,  HasTraumaUnit=false, HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.General,
                Phone="325-670-2000"
            },
 
            // ── Tyler ──────────────────────────────────────────────────
            new(){
                Id="TX-H25", Name="UT Health Tyler",
                City="Tyler", County="Smith",
                Location=new(){Lat=32.3513, Lng=-95.3011},
                AvailableBeds=14, HasTraumaUnit=true,  HasBurnUnit=false,
                HasCardiacUnit=true,  HasPediatricUnit=false, HasStrokeUnit=true,
                PrimarySpecialty=HospitalSpecialty.Trauma,
                Phone="903-531-8000"
            },
        };
    }
}
