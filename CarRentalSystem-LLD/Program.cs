using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Models;
using CarRentalSystem_LLD.Services;

namespace CarRentalSystem;

public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Car Rental System (C# LLD) ===");

        ICarRentalService rentalService = CarRentalService.Instance;

        // Setup: create a branch and some cars
        Branch downtown = rentalService.AddBranch("Downtown", "Amsterdam Central");
        rentalService.AddCar(downtown.Id, "Toyota Camry", CarType.Sedan);
        rentalService.AddCar(downtown.Id, "BMW X5", CarType.Suv);
        rentalService.AddCar(downtown.Id, "Audi A8", CarType.Luxury);

        var customer = new Customer(Guid.NewGuid().ToString(), "Alice", "alice@example.com");

        DateTime start = DateTime.UtcNow.AddHours(1);
        DateTime end = start.AddHours(4);

        var available = rentalService.SearchCars(downtown.Id, start, end, CarType.Sedan);

        Console.WriteLine($"Available Sedans at {downtown.Name}: {available.Count}");
        foreach (var car in available)
        {
            Console.WriteLine($" - {car.Model} ({car.Type})");
        }

        if (available.Count > 0)
        {
            var booking = rentalService.CreateBooking(customer, available[0].Id, start, end);
            Console.WriteLine($"Booking created with Id: {booking.Id}, price: {booking.TotalAmount}");
        }

        Console.WriteLine("Demo complete.");
    }
}
