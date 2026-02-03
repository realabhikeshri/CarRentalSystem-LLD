using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Exceptions;
using CarRentalSystem_LLD.Models;
using CarRentalSystem_LLD.Repositories;
using CarRentalSystem_LLD.Strategies.Pricing;
using CarRentalSystem_LLD.Strategies.Search;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Services
{
    public sealed class CarRentalService : ICarRentalService
    {
        private static readonly object _sync = new();
        private static CarRentalService? _instance;
        public static CarRentalService Instance
        {
            get
            {
                if (_instance == null)
                {
                    lock (_sync)
                    {
                        _instance ??= new CarRentalService();
                    }
                }
                return _instance;
            }
        }

        private readonly ICarRepository _carRepository;
        private readonly IBookingRepository _bookingRepository;
        private readonly IPricingStrategy _pricingStrategy;
        private readonly ISearchStrategy _searchStrategy;

        private CarRentalService()
        {
            _carRepository = new InMemoryCarRepository();
            _bookingRepository = new InMemoryBookingRepository();
            _pricingStrategy = new HourlyPricingStrategy();
            _searchStrategy = new CheapestCarStrategy(_pricingStrategy);
        }

        public Branch AddBranch(string name, string location)
        {
            var branch = new Branch(Guid.NewGuid().ToString(), name, location);
            _carRepository.AddBranch(branch);
            return branch;
        }

        public void AddCar(string branchId, string model, CarType type)
        {
            var branch = _carRepository.GetBranchById(branchId)
                ?? throw new ArgumentException("Invalid branch id");

            var car = new Car(Guid.NewGuid().ToString(), model, type, branch);
            branch.AddCar(car);
            _carRepository.AddCar(car);
        }

        public List<Car> SearchCars(string branchId, DateTime start, DateTime end, CarType? type = null)
        {
            return _searchStrategy.Search(_carRepository, branchId, start, end, type);
        }

        public Booking CreateBooking(Customer customer, string carId, DateTime start, DateTime end)
        {
            var car = _carRepository.GetCarById(carId)
                ?? throw new CarNotAvailableException("Car not found");

            // concurrency safety at Car level
            var bookingId = Guid.NewGuid().ToString();
            if (!car.TryAddBooking(bookingId, start, end))
            {
                throw new CarNotAvailableException("Car is not available for the selected time");
            }

            var amount = _pricingStrategy.CalculatePrice(car, start, end);
            var booking = new Booking(bookingId, customer, car, start, end, amount);
            _bookingRepository.Save(booking);
            return booking;
        }
    }
}
