public class MessageModel
{
    public MessageModel() { }

    public MessageModel(long id, long reservationId, bool isRead, string title, string description)
    {
        Id = id;
        ReservationId = reservationId;
        IsRead = isRead;
        Title = title;
        Description = description;
    }

    public long Id { get; set; }
    public long ReservationId { get; set; }
    public bool IsRead { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
}