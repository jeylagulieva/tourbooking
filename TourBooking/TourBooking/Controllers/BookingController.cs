using Service.Services.IServices;

namespace TourBooking.Controllers
{
    public class BookingController
    {
        private readonly IBookingService _bookingService;
        private readonly ITourService _tourService;

        public BookingController(IBookingService bookingService, ITourService tourService)
        {
            _bookingService = bookingService;
            _tourService = tourService;
        }

        public void ShowMenu()
        {
        }
    }
}
