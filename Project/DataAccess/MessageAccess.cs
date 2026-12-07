using Dapper;
using Microsoft.Data.Sqlite;

public class MessageAccess
{
    private SqliteConnection _connection = new SqliteConnection($"Data Source=DataSources/project.db");

    private string Table = "Message";

    public void Write(MessageModel message)
    {
        if (message.Id == 0)
        {
            message.Id = GetNextMessageId();
        }

        string sql = $"INSERT INTO {Table} (id, reservationId, isRead, title, description) VALUES (@Id, @ReservationId, @IsRead, @Title, @Description)";
        _connection.Execute(sql, message);
    }

    public List<MessageModel> SelectByReservationId(long reservationId)
    {
        string sql = $"SELECT * FROM {Table} WHERE reservationId = @ReservationId";
        return _connection.Query<MessageModel>(sql, new { ReservationId = reservationId }).ToList();
    }

    public void MarkAsRead(long id)
    {
        string sql = $"UPDATE {Table} SET isRead = 1 WHERE id = @Id";
        _connection.Execute(sql, new { Id = id });
    }

    public long GetNextMessageId()
    {
        string sql = $"SELECT COALESCE(MAX(id), 0) + 1 FROM {Table}";
        return _connection.ExecuteScalar<long>(sql);
    }

}