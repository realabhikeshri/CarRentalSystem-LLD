using CarRentalSystem_LLD.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Models
{
    public class Car
    {
        public string Id { get; }
        public string Model { get; }
        public CarType Type { get; }
        public Branch Branch { get; }

        // BookingId -> (Start, End)
        private readonly ConcurrentDictionary<string, (DateTime Start, DateTime End)> _bookings = new();

        public Car(string id, string model, CarType type, Branch branch)
        {
            Id = id;
            Model = model;
            Type = type;
            Branch = branch;
        }

        public bool IsAvailable(DateTime start, DateTime end)
        {
            foreach (var kv in _bookings.Values)
            {
                if (start < kv.End && end > kv.Start)
                {
                    return false;
                }
            }
            return true;
        }

        public bool TryAddBooking(string bookingId, DateTime start, DateTime end)
        {
            if (!IsAvailable(start, end))
                return false;

            return _bookings.TryAdd(bookingId, (start, end));
        }
    }
}
