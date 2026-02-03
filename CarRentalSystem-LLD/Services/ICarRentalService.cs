using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Services
{
    public interface ICarRentalService
    {
        Branch AddBranch(string name, string location);
        void AddCar(string branchId, string model, CarType type);
        List<Car> SearchCars(string branchId, DateTime start, DateTime end, CarType? type = null);
        Booking CreateBooking(Customer customer, string carId, DateTime start, DateTime end);
    }
}
