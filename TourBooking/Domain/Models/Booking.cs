using Domain.Enums;

namespace Domain.Models
{
    public sealed class Booking : BaseEntity
    {
        public string CustomerName { get; set; } = string.Empty;
        public int SeatCount { get; set; }
        public BookingStatus Status { get; set; } = BookingStatus.Active;
        public decimal TotalPrice { get; set; }

        public int TourId { get; set; }
        public Tour Tour { get; set; } = null!;
    }
}
