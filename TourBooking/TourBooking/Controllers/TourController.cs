using Service.Services.IServices;

namespace TourBooking.Controllers
{
    public class TourController
    {
        private readonly ITourService _tourService;

        public TourController(ITourService tourService)
        {
            _tourService = tourService;
        }

        public void ShowMenu()
        {
        }
    }
}
