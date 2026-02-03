using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Repositories
{
    public interface ICarRepository
    {
        void AddBranch(Branch branch);
        Branch? GetBranchById(string branchId);
        void AddCar(Car car);
        Car? GetCarById(string carId);
        List<Car> GetAvailableCars(string branchId, DateTime start, DateTime end, CarType? type = null);
    }
}
