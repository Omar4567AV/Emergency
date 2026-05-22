using EmergencyDispatch.Data;
using EmergencyDispatch.Models;
using Microsoft.EntityFrameworkCore;

namespace EmergencyDispatch.Services
{
    public interface IResourceRepository
    {
        IReadOnlyList<DispatchCenter> GetAllCenters();
        IReadOnlyList<Hospital>       GetAllHospitals();
        Task SaveChangesAsync();
    }

    public class TexasResourceRepository : IResourceRepository
    {
        private readonly DispatchDbContext _db;

        public TexasResourceRepository(DispatchDbContext db) => _db = db;

        // Include Vehicles so the dispatch engine can read and mutate availability
        public IReadOnlyList<DispatchCenter> GetAllCenters() =>
            _db.Centers.Include(c => c.Vehicles).ToList().AsReadOnly();

        public IReadOnlyList<Hospital> GetAllHospitals() =>
            _db.Hospitals.ToList().AsReadOnly();

        public Task SaveChangesAsync() => _db.SaveChangesAsync();
    }
}
