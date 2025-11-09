namespace Library_system.Models
{
    public class Reservation
    {
        public int ReservationId { get; set; }
        public int BookId { get; set; }
        public int PatronId { get; set; }
        public DateTime ReservationDate { get; set; }
        public Status ReservationStatus { get; set; }
    }

    public enum Status
    {
        Reserved,
        Completed,
        Cancelled
    }
}
