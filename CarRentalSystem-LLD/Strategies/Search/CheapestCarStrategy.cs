using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using CarRentalSystem_LLD.Repositories;
using CarRentalSystem_LLD.Strategies.Pricing;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Strategies.Search
{
    public class CheapestCarStrategy : ISearchStrategy
    {
        private readonly IPricingStrategy _pricingStrategy;

        public CheapestCarStrategy(IPricingStrategy pricingStrategy)
        {
            _pricingStrategy = pricingStrategy;
        }

        public List<Car> Search(
            ICarRepository carRepository,
            string branchId,
            DateTime start,
            DateTime end,
            CarType? type = null)
        {
            var cars = carRepository.GetAvailableCars(branchId, start, end, type);
            return cars
                .OrderBy(c => _pricingStrategy.CalculatePrice(c, start, end))
                .ToList();
        }
    }
}
