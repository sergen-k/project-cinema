public class ParkingReservationLogic
{ 
       
    private ParkingReservationAccess _parkingReservationAccess = new();

   public void Insert(ParkingReservationModel reservation)
{
    _parkingReservationAccess.Insert(reservation);
}

public List<int> GetTakenIds(long start, long end)
{
    List<ParkingReservationModel> all = _parkingReservationAccess.SelectAll();

    return (from reservation in all
            where reservation.StartTime < end && reservation.EndTime > start
            select reservation.ParkingId).ToList();
}
}