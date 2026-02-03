using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Enums
{
    public enum CarType
    {
        Sedan = 1,
        Suv = 2,
        Hatchback = 3,
        Luxury = 4
    }

    public static class CarTypePricingExtensions
    {
        private static readonly Dictionary<CarType, decimal> BasePricePerHour = new()
    {
        { CarType.Sedan, 50m },
        { CarType.Suv, 80m },
        { CarType.Hatchback, 40m },
        { CarType.Luxury, 150m }
    };

        public static decimal GetBasePricePerHour(this CarType type)
        {
            return BasePricePerHour[type];
        }
    }
}
