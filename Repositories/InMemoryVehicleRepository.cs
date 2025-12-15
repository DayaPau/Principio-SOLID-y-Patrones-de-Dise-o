using Best_Practices.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Best_Practices.Repositories
{
    public class InMemoryVehicleRepository : IVehicleRepository
    {
        private readonly ICollection<Vehicle> _vehicles;

        public InMemoryVehicleRepository()
        {
            _vehicles = new List<Vehicle>();
        }

        public void AddVehicle(Vehicle vehicle)
        {
            _vehicles.Add(vehicle);
        }

        public Vehicle Find(Guid id)
        {
            var vehicle = _vehicles.FirstOrDefault(v => v.ID == id);
            if (vehicle == null)
                throw new Exception("Vehicle not found");

            return vehicle;
        }

        public ICollection<Vehicle> GetAll()
        {
            return _vehicles;
        }
    }
}
