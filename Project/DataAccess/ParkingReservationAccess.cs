using Dapper;
using Microsoft.Data.Sqlite;

public class ParkingReservationAccess
{
    private readonly SqliteConnection _connection;

    public ParkingReservationAccess()
    {
        _connection = new SqliteConnection($"Data Source=DataSources/project.db");
    }

    public void Insert(ParkingReservationModel parking)
    {
        string sql = @"INSERT INTO ParkingReservation
                       (ParkingId, ReservationId, LicensePlate, StartTime, EndTime, TotalCost)
                       VALUES
                       (@ParkingId, @ReservationId, @LicensePlate, @StartTime, @EndTime, @TotalCost)";

        _connection.Execute(sql, parking);
    }


public List<ParkingReservationModel> SelectAll()
{
    string sql = "SELECT * FROM ParkingReservation";
    return _connection.Query<ParkingReservationModel>(sql).ToList();
}
}