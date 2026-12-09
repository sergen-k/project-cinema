public class ParkingModel
{
    public int Id { get; set; }

    public CarPark Type { get; set; } 

    public double Cost { get; set; }

    public int GridRow { get; set; }

    public int GridColumn { get; set; }
    

    public ParkingModel()
    {
        
    }
    public ParkingModel(int id, CarPark type, double cost, int gridRow, int gridColumn)
    {
        Id = id;
        Type = type;
        Cost = cost;
        GridRow = gridRow;
        GridColumn = gridColumn;
    }
}