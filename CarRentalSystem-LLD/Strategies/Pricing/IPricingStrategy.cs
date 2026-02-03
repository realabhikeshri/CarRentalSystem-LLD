using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Strategies.Pricing
{
    public interface IPricingStrategy
    {
        decimal CalculatePrice(Car car, DateTime start, DateTime end);
    }
}
