using CarRentalSystem_LLD.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Models
{
    public class Booking
    {
        public string Id { get; }
        public Customer Customer { get; }
        public Car Car { get; }
        public DateTime StartTime { get; }
        public DateTime EndTime { get; }
        public decimal TotalAmount { get; }
        public BookingStatus Status { get; private set; }

        public Booking(string id, Customer customer, Car car,
            DateTime startTime, DateTime endTime, decimal totalAmount)
        {
            Id = id;
            Customer = customer;
            Car = car;
            StartTime = startTime;
            EndTime = endTime;
            TotalAmount = totalAmount;
            Status = BookingStatus.Confirmed;
        }

        public void Complete()
        {
            Status = BookingStatus.Completed;
        }

        public void Cancel()
        {
            Status = BookingStatus.Cancelled;
        }
    }
}
