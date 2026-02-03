using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Exceptions
{
    public class CarNotAvailableException : Exception
    {
        public CarNotAvailableException(string message) : base(message)
        {
        }
    }
}
