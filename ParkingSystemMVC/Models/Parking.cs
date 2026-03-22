namespace ParkingSystemMVC.Models
{
    public class Parking
    {
        public int Id { get; set; }
        public string VehicleNumber { get; set; }
        public string VehicleType { get; set; }
        public DateTime EntryTime { get; set; }
        public DateTime? ExitTime { get; set; }
        public decimal? Charges { get; set; }
    }
}
