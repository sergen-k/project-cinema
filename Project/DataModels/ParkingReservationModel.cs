
public class ParkingReservationModel
{
  public int Id { get; set; }
  public int ParkingId { get; set; }
  public int UserId { get; set; }
  public long StartTime { get; set; }

  public long ReservationId {get; set;} 
  public string LicensePlate {get; set;}
  public long EndTime { get; set; }
  public double TotalCost { get; set; }
}