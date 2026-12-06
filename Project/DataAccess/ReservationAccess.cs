using Dapper;
using Microsoft.Data.Sqlite;

public class ReservationAccess : IDataAccess<ReservationModel>
{

    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/project.db");

    private string Table = "Reservation";

    public void Write(ReservationModel reservation)
    {
        string sql = $"INSERT INTO {Table} (movieShowingId, userId, people) VALUES (@MovieShowingId, @UserId, @People)";
        _connection.Execute(sql, reservation);
    }

    public long WriteAndGetId(ReservationModel reservation)
    {
        string sql = $@"INSERT INTO {Table}
                        (movieShowingId, userId, people)
                        VALUES (@MovieShowingId, @UserId, @People)
                        RETURNING id";

        return _connection.Query<long>(sql, reservation).First();
    }
    
    public long getNextReservationId()
    {
        string sql = $"SELECT COALESCE(MAX(id), 0) + 1 FROM {Table}";

        return _connection.ExecuteScalar<long>(sql);
    }


    public ReservationModel SelectAllById(int id )
    {
        string sql = $"SELECT * FROM {Table} WHERE  id = @Id";
        return _connection.QueryFirstOrDefault<ReservationModel>(sql, new {Id = id});
    }

    public List<ReservationModel> GetByUser(UserModel user)
    {
        string sql = $"SELECT * FROM {Table} WHERE userId = @UserId";
        return _connection.Query<ReservationModel>(sql, new { UserId = user.Id}).ToList();
    }
    public List<ReservationModel> SelectByUserId(long userId)
    {
        string sql = $"SELECT * FROM {Table} WHERE userId = @UserId";
        return _connection.Query<ReservationModel>(sql, new { UserId = userId }).ToList();
    }

    public List<ReservationModel> SelectByTimetableId(long timetableId)
    {
        string sql = $"SELECT * FROM {Table} WHERE movieShowingId = @TimetableId";
        return _connection.Query<ReservationModel>(sql, new { TimetableId = timetableId }).ToList();
    }

    public void Update(ReservationModel reservation)
    {
        string sql = $"UPDATE {Table} SET movieShowingId = @MovieShowingId, userId = @UserId, peaple = @Peaple WHERE id = @Id";
        _connection.Execute(sql, reservation);
    }

    public void Delete(ReservationModel reservation)
    {
        string sql = $"DELETE FROM {Table} WHERE id = @Id";
        _connection.Execute(sql, new { Id = reservation.Id });
    }

    public List<ReservationModel> SelectByEvent(EventModel _event)
    {
        string sql = @"SELECT Reservation.* FROM Reservation
                        INNER JOIN Timetable on Timetable.id = Reservation.movieShowingId
                        INNER JOIN EventTimetable ON EventTimetable.timetableId = Timetable.id
                        WHERE EventTimetable.eventId = @Id";

        return _connection.Query<ReservationModel>(sql, new { _event.Id}).ToList(); 
    }
}