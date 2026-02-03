using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using CarRentalSystem_LLD.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Strategies.Search
{
    public class NearestCarStrategy : ISearchStrategy
    {
        public List<Car> Search(
            ICarRepository carRepository,
            string branchId,
            DateTime start,
            DateTime end,
            CarType? type = null)
        {
            return carRepository.GetAvailableCars(branchId, start, end, type).ToList();
        }
    }
}
