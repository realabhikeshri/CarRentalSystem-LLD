using CarRentalSystem_LLD.Enums;
using CarRentalSystem_LLD.Exceptions;
using CarRentalSystem_LLD.Models;
using CarRentalSystem_LLD.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CarRentalSystem_LLD.Services
{
    public class BookingService
    {
        private readonly IBookingRepository _bookingRepository;

        public BookingService(IBookingRepository bookingRepository)
        {
            _bookingRepository = bookingRepository;
        }

        public Booking GetBooking(string bookingId)
        {
            return _bookingRepository.GetById(bookingId)
                ?? throw new BookingNotFoundException($"Booking {bookingId} not found");
        }

        public void CompleteBooking(string bookingId)
        {
            var booking = GetBooking(bookingId);
            booking.Complete();
            _bookingRepository.Update(booking);
        }

        public void CancelBooking(string bookingId)
        {
            var booking = GetBooking(bookingId);
            if (booking.Status == BookingStatus.Completed)
                throw new InvalidOperationException("Cannot cancel a completed booking");

            booking.Cancel();
            _bookingRepository.Update(booking);
        }
    }
}
