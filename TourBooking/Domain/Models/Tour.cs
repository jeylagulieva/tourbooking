namespace Domain.Models
{
    public sealed class Tour : BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string Destination { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public decimal Price { get; set; }
        public int Capacity { get; set; }
        public List<Booking> Bookings { get; set; } = new();
    }
}