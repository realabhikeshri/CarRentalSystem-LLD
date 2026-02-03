using CarRentalSystem_LLD.Enums;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Models
{
    public class Branch
    {
        public string Id { get; }
        public string Name { get; }
        public string Location { get; }

        private readonly ConcurrentDictionary<string, Car> _cars = new();

        public Branch(string id, string name, string location)
        {
            Id = id;
            Name = name;
            Location = location;
        }

        public ICollection<Car> Cars => _cars.Values;

        public void AddCar(Car car)
        {
            _cars[car.Id] = car;
        }

        public bool TryGetCar(string carId, out Car? car)
        {
            return _cars.TryGetValue(carId, out car);
        }

        public IEnumerable<Car> GetAvailableCars(DateTime start, DateTime end, CarType? type = null)
        {
            return _cars.Values
                .Where(c => (!type.HasValue || c.Type == type.Value) && c.IsAvailable(start, end));
        }
    }
}
