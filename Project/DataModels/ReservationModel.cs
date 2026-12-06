
    public class ReservationModel {
    public ReservationModel(long id, long movieShowingId, long userId, long people, double totalCost)
    {
        Id = id;
        MovieShowingId = movieShowingId;
        UserId = userId;
        People = people;
        TotalCost = totalCost;


    }

    public ReservationModel() { }

    public long Id { get; set; }
    public long MovieShowingId { get; set; }
    public long UserId { get; set; }
    public long People { get; set; }

    public double TotalCost { get; set;}
 }