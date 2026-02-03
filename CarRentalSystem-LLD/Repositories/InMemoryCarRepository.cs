using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Repositories
{

    public class InMemoryCarRepository : ICarRepository
    {
        private readonly ConcurrentDictionary<string, Branch> _branches = new();
        private readonly ConcurrentDictionary<string, Car> _cars = new();

        public void AddBranch(Branch branch)
        {
            _branches[branch.Id] = branch;
        }

        public Branch? GetBranchById(string branchId)
        {
            _branches.TryGetValue(branchId, out var branch);
            return branch;
        }

        public void AddCar(Car car)
        {
            _cars[car.Id] = car;
        }

        public Car? GetCarById(string carId)
        {
            _cars.TryGetValue(carId, out var car);
            return car;
        }

        public List<Car> GetAvailableCars(string branchId, DateTime start, DateTime end, CarType? type = null)
        {
            var branch = GetBranchById(branchId);
            if (branch == null) return new List<Car>();
            return branch.GetAvailableCars(start, end, type).ToList();
        }
    }
}
