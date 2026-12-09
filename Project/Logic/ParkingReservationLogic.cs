public class ParkingReservationLogic
{ 
       
    private ParkingReservationAccess _parkingReservationAccess = new();

   public void Insert(ParkingReservationModel reservation)
{
    _parkingReservationAccess.Insert(reservation);
}



}