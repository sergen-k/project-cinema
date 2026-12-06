public class ParkingReservationLogic
{
    private ParkingReservationAccess _parkingReservationAccess = new();

    public int Insert(ParkingReservationModel reservation)
    {
        return _parkingReservationAccess.Insert(reservation);
    }

    



}