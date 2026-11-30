
using Dapper;
using Microsoft.Data.Sqlite;


public class ReservationAccess : IDataAccess<ReservationModel>
{

    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/project.db");

    private string Table = "Reservation";

    private long Today = new DateTimeOffset(DateTime.Today).ToUnixTimeSeconds();

    private static long monthAgo = new DateTimeOffset(DateTime.Today.AddMonths(-1)).ToUnixTimeSeconds();
    private long weekAgo = new DateTimeOffset(DateTime.Today.AddDays(-7)).ToUnixTimeSeconds();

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
        string sql = $"Select SUM(Reservation.TotalCost) FROM {Table} JOIN TimeTable ON Reservation.movieShowingID = Timetable.id  Where Timetable.movieid = @id AND Timetable.startTime > @yesterday";
        return _connection.QuerySingle<double>(sql, new
        {
            id = movie.Id,
            yesterday = Yesterday

        });

    }

    public double GetTotalCostBetweenTwoDates(MovieModel movie, long startTime, long endTime)
    {
        string sql = $"SELECT COALESE(sum(Reservation.Totalcost), 0) FROM {Table} JOIN Timetable ON Reservation.movieShowingID = Timetable.id WHERE Timetable.movieid = @id AND Timetable.startTime > @startDate AND Timetable.startTime < @endDate";
        return _connection.QuerySingle<double>(sql, new { id = movie.Id, startDate = startTime , endDate = endTime });
    }

    // public double GetTotalCostPastMonth(MovieModel movie)
    // {
    //     string sql = $"SELECT COALESE(sum(Reservation.Totalcost))"
    // }





    public void Delete(ReservationModel reservation)
    {
        string sql = $"DELETE FROM {Table} WHERE id = @Id";
        _connection.Execute(sql, new { Id = reservation.Id });
    }
}