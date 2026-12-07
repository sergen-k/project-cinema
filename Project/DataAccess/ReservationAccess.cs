
using Dapper;
using Microsoft.Data.Sqlite;


public class ReservationAccess : IDataAccess<ReservationModel>
{

    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/project.db");

    private string Table = "Reservation";

    private long Today = new DateTimeOffset(DateTime.Today).ToUnixTimeSeconds();

    private static long MonthAgo = new DateTimeOffset(DateTime.Today.AddMonths(-1)).ToUnixTimeSeconds();
    private long WeekAgo = new DateTimeOffset(DateTime.Today.AddDays(-7)).ToUnixTimeSeconds();

    private static long Yesterday = new DateTimeOffset(DateTime.Today.AddDays(-1)).ToUnixTimeSeconds();

    public void Write(ReservationModel reservation)
    {
        string sql = $"INSERT INTO {Table} (movieShowingId, userId, people,totalCost) VALUES (@MovieShowingId, @UserId, @People,@TotalCost)";
        _connection.Execute(sql, reservation);
    }

    public long WriteAndGetId(ReservationModel reservation)
    {
        string sql = $@"INSERT INTO {Table}
                        (movieShowingId, userId, people,totalCost)
                        VALUES (@MovieShowingId, @UserId, @People,@TotalCost)
                        RETURNING id";

        return _connection.Query<long>(sql, reservation).First();
    }

    public long getNextReservationId()
    {
        string sql = $"SELECT COALESCE(MAX(id), 0) + 1 FROM {Table}";

        return _connection.ExecuteScalar<long>(sql);
    }


    public ReservationModel SelectAllById(int id)
    {
        string sql = $"SELECT * FROM {Table} WHERE  id = @Id";
        return _connection.QueryFirstOrDefault<ReservationModel>(sql, new { Id = id });
    }

    public List<ReservationModel> GetByUser(UserModel user)
    {
        string sql = $"SELECT * FROM {Table} WHERE userId = @UserId";
        return _connection.Query<ReservationModel>(sql, new { UserId = user.Id }).ToList();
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

    public double GetTotalCostByMovie(MovieModel movie)
    {

        string sql = $"SELECT COALESCE(SUM(reservation.TotalCost), 0) FROM {Table} JOIN TimeTable ON Reservation.movieShowingID = Timetable.id  Where Timetable.movieid = @id";
        return _connection.QuerySingle<double>(sql, new { id = movie.Id });
    }

    public double GetTotalCostToday(MovieModel movie)
    {
        string sql = $"Select SUM(Reservation.TotalCost) FROM {Table} JOIN TimeTable ON Reservation.movieShowingID = Timetable.id  Where Timetable.movieid = @id AND Timetable.startTime > @today";
        return _connection.QuerySingle<double>(sql, new
        {
            id = movie.Id,
            today = Today

        });

    }

    public double GetTotalCostYesterday(MovieModel movie)
    {
        string sql = $"Select COALESCE(SUM(Reservation.TotalCost), 0) FROM {Table} JOIN TimeTable ON Reservation.movieShowingId = Timetable.id  Where Timetable.movieid = @id AND Timetable.startTime > @yesterday";
        return _connection.QuerySingle<double>(sql, new
        {
            id = movie.Id,
            yesterday = Yesterday

        });

    }

    public double GetTotalCostBetweenTwoDates(MovieModel movie, long startTime, long endTime)
    {
        string sql = $"SELECT COALESCE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingId = Timetable.id WHERE Timetable.movieid = @id AND Timetable.startTime > @startDate AND Timetable.startTime < @endDate";
        return _connection.QuerySingle<double>(sql, new { id = movie.Id, startDate = startTime, endDate = endTime });
    }

    public double GetTotalCostPastWeek(MovieModel movie)
    {
        string sql = $"SELECT COALESCE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingId = Timetable.id WHERE Timetable.movieid = @id  AND Timetable.startTime >= @weekAgo AND Timetable.startTime <= @today";

        return _connection.QuerySingle<double>(sql, new { id = movie.Id, weekAgo = WeekAgo, today = Today});
    }
     

     
    public double GetTotalCostPastMonth(MovieModel movie)
    {
        string sql = $"SELECT COALESCE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingId = Timetable.id WHERE Timetable.movieid = @id  AND Timetable.startTime >= @monthAgo AND Timetable.startTime <= @today";

        return _connection.QuerySingle<double>(sql, new { id = movie.Id, monthAgo = MonthAgo, today = Today});
    }

   public double GetTotalCostBeforeDate(MovieModel movie, long Date)
{
    string sql = $"SELECT COALESCE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingId = Timetable.id WHERE Timetable.movieid = @id AND Timetable.startTime < @date";

    return _connection.QuerySingle<double>(sql, new { id = movie.Id, date = Date });
}


    public double GetTotalCostAfterDate(MovieModel movie, long Date)
{
    long dayAfter = Date + 86400;
    string sql = $"SELECT COALESCE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingId = Timetable.id WHERE Timetable.movieid = @id AND Timetable.startTime >= @dayAfter";

    return _connection.QuerySingle<double>(sql, new { id = movie.Id, dayAfter = dayAfter });
}


    
    public double GetTotalCostOnDate(MovieModel movie, long Date)
{
    long dayAfter = Date + 86400;
    string sql = $"SELECT COALESCE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingId = Timetable.id WHERE Timetable.movieid = @id AND Timetable.startTime >= @date AND Timetable.startTime < @dayAfter";

    return _connection.QuerySingle<double>(sql, new { id = movie.Id, date = Date, dayAfter = dayAfter });
}


public double GetTotalCostByTimetable(TimetableModel timetable)
{
    string sql = $"SELECT COALESCE(SUM(Reservation.Totalcost), 0) FROM {Table} WHERE Reservation.movieShowingId = @id";

    return _connection.QuerySingle<double>(sql, new { id = timetable.Id });
}


public double GetTotalCostByEvent(EventModel ev)
{
    string sql = $@"SELECT COALESCE(SUM(Reservation.Totalcost), 0)   FROM {Table}   JOIN EventTimetable ON Reservation.movieShowingId = EventTimetable.TimetableId   WHERE EventTimetable.EventId = @id";
                  
    return _connection.QuerySingle<double>(sql, new { id = ev.Id });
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