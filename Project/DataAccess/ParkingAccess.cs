
using Dapper;
using Microsoft.Data.Sqlite;

public class ParkingAccess : IDataAccess<ParkingModel>
{
    private string Table = "Parking";

    private SqliteConnection _connection =
        new SqliteConnection("Data Source=DataSources/project.db");

   public void Write(ParkingModel parking)
{
    string sql = $@"
        INSERT INTO {Table} (Type, Cost, GridRow, GridColumn)
        VALUES (@Type, @Cost, @GridRow, @GridColumn);";

    _connection.Execute(sql, parking);
}
    public ParkingModel SelectAllById(int id)
    {
        string sql = $@"
            SELECT * FROM {Table}
            WHERE Id = @id;";

        return _connection.QuerySingle<ParkingModel>(
            sql, new { id });
    }


    public List<ParkingModel> SelectAll()
{
    string sql = $@"
        SELECT * FROM {Table};";

    return _connection.Query<ParkingModel>(sql).ToList();
}

    public void Update(ParkingModel parking)
    {
        string sql = $@"
            UPDATE {Table}
            SET ...
            WHERE Id = @Id;";

        _connection.Execute(sql, parking);
    }

    public void Delete(ParkingModel parking)
    {
        string sql = $@"
            DELETE FROM {Table}
            WHERE Id = @Id;";

        _connection.Execute(sql, parking);
    }
}