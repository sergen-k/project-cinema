    using Dapper;
    using Microsoft.Data.Sqlite;
public class ParkingReservationAccess
{
    private const string Table = "ParkingReservation";
    private readonly SqliteConnection _connection;
    
    public ParkingReservationAccess()
    {
        _connection = new SqliteConnection("Data Source=YourDatabase.db");
    }

    public int Insert(ParkingReservationModel reservation)
    {
        string sql = $@"INSERT INTO {Table} (ParkingId, UserId, StartTime, EndTime, TotalCost)
                        VALUES (@ParkingId, @UserId, @StartTime, @EndTime, @TotalCost);
                        SELECT last_insert_rowid();";

        return _connection.QuerySingle<int>(sql, reservation);
    }

 
 
}