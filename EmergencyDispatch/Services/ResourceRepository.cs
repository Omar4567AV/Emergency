using EmergencyDispatch.Data;
using EmergencyDispatch.Models;

namespace EmergencyDispatch.Services
{
    public interface IResourceRepository
    {
        IReadOnlyList<DispatchCenter> GetAllCenters();
        IReadOnlyList<Hospital>       GetAllHospitals();
    }

    public class TexasResourceRepository : IResourceRepository
    {
        private readonly List<DispatchCenter> _centers;
        private readonly List<Hospital>       _hospitals;

        public TexasResourceRepository()
        {
            _centers   = TexasResourceDatabase.GetCenters();
            _hospitals = TexasResourceDatabase.GetHospitals();
        }

        public IReadOnlyList<DispatchCenter> GetAllCenters()   => _centers.AsReadOnly();
        public IReadOnlyList<Hospital>       GetAllHospitals() => _hospitals.AsReadOnly();
    }
}
