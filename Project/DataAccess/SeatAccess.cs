using Dapper;
using Microsoft.Data.Sqlite;

public class SeatAccess : IDataAccess<SeatModel>
{

    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/project.db");

    private string Table = "Seat";

    public void Write(SeatModel reservation)
    {
        string sql = $"INSERT INTO {Table} (roomnumber, seattype, seatCost) VALUES (@RoomNumber, @SeatType, @SeatCost)";
        _connection.Execute(sql, reservation);
    }

    public SeatModel SelectAllById(int id)
    {
        string sql = $"SELECT * FROM {Table} WHERE  id = @Id";
        return _connection.QueryFirstOrDefault<SeatModel>(sql, new { Id = id });
    }

    public SeatModel SelectFromSeatOrder(SeatOrderModel model)
    {
        string sql = $"SELECT * FROM {Table} WHERE id = @SeatId";
        return _connection.QueryFirstOrDefault<SeatModel>(sql, model);
    }


    public List<SeatModel> SelectByRoom(int room)
    {
        string sql = $"SELECT * FROM {Table} WHERE roomnumber = @RoomNumber";
        return _connection.Query<SeatModel>(sql, new { RoomNumber = room }).ToList();
    }


    public void Update(SeatModel Seat)
    {
        string sql = $"UPDATE {Table} SET roomnumber = @RoomNumber, seattype = @SeatType, seatCost = @SeatCost WHERE id = @Id";
        _connection.Execute(sql, Seat);
    }


    public List<SeatModel> SelectOrderedSeatsForViewing(TimetableModel timetableModel)
    {
        string sql = $@"
            SELECT Seat.* from Timetable
                INNER JOIN Reservation on Reservation.movieShowingId = Timetable.id
                INNER JOIN SeatOrder on SeatOrder.reservationId = Reservation.id
                INNER JOIN Seat on Seat.id = SeatOrder.seatId
                where Timetable.id = @Id
        ";
        return _connection.Query<SeatModel>(sql, timetableModel).ToList();

    }

    public void Delete(SeatModel Seat)
    {
        string sql = $"DELETE FROM {Table} WHERE id = @Id";
        _connection.Execute(sql, new { Id = Seat.Id });
    }

    public bool IsSeatReserved(TimetableModel timeslot, SeatModel seat)
    {
        string sql = @"select count(*) from SeatOrder
                        INNER JOIN Reservation on reservationId = Reservation.id
                        WHERE 
                        seatId = @Seat
                        AND
                        Reservation.movieShowingId = @Timeslot";



        return _connection.ExecuteScalar<int>(sql, new { Timeslot = timeslot.Id, Seat = seat.Id }) != 0;
    }
}