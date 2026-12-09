using Dapper;
using Microsoft.Data.Sqlite;

public class UserAccess : IDataAccess<UserModel>
{
    private SqliteConnection _connection =
        new SqliteConnection("Data Source=DataSources/project.db");
    private string Table = "User";

    public UserAccess()
    {
    }

    public void Write(UserModel model)
    {
        model.Id = GetNextUserId();

        string sql = $@"INSERT INTO {Table} 
                        (Id, FirstName, LastName, Email, phoneNumber, Password, DateOfBirth, Role) 
                        VALUES (@Id, @FirstName, @LastName, @Email, @PhoneNumber, @Password, @DateOfBirth, @Role)";
        _connection.Execute(sql, model);
    }

    public long GetNextUserId()
    {
        string sql = $"SELECT COALESCE(MAX(id), 0) + 1 FROM {Table}";

        return _connection.ExecuteScalar<long>(sql);
    }

    public UserModel SelectAllById(int id)
    {
        string sql = $"SELECT * FROM {Table} WHERE Id = @Id";
        return _connection.QueryFirstOrDefault<UserModel>(sql, new { Id = id });
    }
public List<UserModel> SelectAll()
{
    string sql = $"SELECT * FROM {Table}";
    return _connection.Query<UserModel>(sql).ToList();
}


    public void Update(UserModel model)
    {
        string sql = $@"UPDATE {Table} 
                        SET FirstName = @FirstName, LastName = @LastName, Email = @Email, phoneNumber  = @PhoneNumber, 
                            Password = @Password, DateOfBirth = @DateOfBirth, Role = @Role 
                        WHERE Id = @Id";
        _connection.Execute(sql, model);
    }
    
    public void Delete(UserModel model)
    {
        _connection.Execute(
            "DELETE FROM Message WHERE reservationId IN (SELECT id FROM Reservation WHERE userId = @Id)",
            model);

        _connection.Execute(
            "DELETE FROM SeatOrder WHERE reservationId IN (SELECT id FROM Reservation WHERE userId = @Id)",
            model);

        _connection.Execute(
            "DELETE FROM ConsumableOrder WHERE reservationId IN (SELECT id FROM Reservation WHERE userId = @Id)",
            model);

        _connection.Execute(
            "DELETE FROM ParkingReservation WHERE reservationId IN (SELECT id FROM Reservation WHERE userId = @Id)",
            model);

        _connection.Execute("DELETE FROM Reservation WHERE userId = @Id", model);

        _connection.Execute($"DELETE FROM {Table} WHERE Id = @Id", model);
    }

    public UserModel SelectByEmail(string email)
    {
        string sql = $"SELECT * FROM {Table} WHERE Email = @Email";
        return _connection.QueryFirstOrDefault<UserModel>(sql, new { Email = email });
    }

    public string GetHashedPassWord(long userID)
    {
        string sql = "SELECT password FROM Users WHERE id = @id";
          return _connection.QueryFirstOrDefault<string>(sql, new { Id = userID });

    }
}