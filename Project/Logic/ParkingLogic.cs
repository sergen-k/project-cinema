public class ParkingLogic

{
    private ParkingAccess _access = new();

    public void Write(ParkingModel parking)
    {
        _access.Write(parking);
    }

    public ParkingModel SelectAllById(int id)
    {
        return _access.SelectAllById(id);
    }

    public void Update(ParkingModel parking)
    {
        _access.Update(parking);
    }

    public void Delete(ParkingModel parking)
    {
        _access.Delete(parking);
    }
}



