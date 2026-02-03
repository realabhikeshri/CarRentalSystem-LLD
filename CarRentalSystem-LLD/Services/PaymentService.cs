using CarRentalSystem_LLD.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Services
{
    public class PaymentService
    {
        public Payment ProcessPayment(Booking booking)
        {
            // Dummy payment — always success in this demo
            var payment = new Payment(Guid.NewGuid().ToString(), booking.Id, booking.TotalAmount);
            payment.MarkSuccessful();
            return payment;
        }
    }
}
