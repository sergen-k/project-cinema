public class MessageLogic
{
    private MessageAccess _messageAccess = new();
    private ReservationAccess _reservationAccess = new();

    public List<MessageModel> GetMessagesForUser(long userId)
    {
        List<ReservationModel> reservations = _reservationAccess.SelectByUserId(userId);
        List<MessageModel> messages = new();

        foreach (ReservationModel reservation in reservations)
        {
            messages.AddRange(_messageAccess.SelectByReservationId(reservation.Id));
        }

        return messages;
    }

    public int GetUnreadCount(long userId)
    {
        return GetMessagesForUser(userId).Count(m => !m.IsRead);
    }

    public void MarkAsRead(long messageId)
    {
        _messageAccess.MarkAsRead(messageId);
    }

    public void SendCancellationMessage(long timetableId)
    {
        List<ReservationModel> reservations = _reservationAccess.SelectByTimetableId(timetableId);

        foreach (ReservationModel reservation in reservations)
        {
            MessageModel message = new MessageModel(
                0,
                reservation.Id,
                false,
                "Your screening has been cancelled",
                "Your reservation has been cancelled. Your refund will be processed within 2-3 business days."
            );

            _messageAccess.Write(message);
        }
    }

    public void SendRescheduleMessage(long timetableId)
    {
        List<ReservationModel> reservations = _reservationAccess.SelectByTimetableId(timetableId);

        foreach (ReservationModel reservation in reservations)
        {
            MessageModel message = new MessageModel(
                0,
                reservation.Id,
                false,
                "Your screening has been rescheduled",
                "The date, time or room for your reservation has changed."
            );

            _messageAccess.Write(message);
        }
    }

    public void SendCancellationMessageEvent(EventModel _event)
    {
        Console.WriteLine(_event.Id);
        List<ReservationModel> reservations = _reservationAccess.SelectByEvent(_event);
        foreach (ReservationModel reservation in reservations)
        {
            MessageModel message = new MessageModel(
                0,
                reservation.Id,
                false,
                "Event canceled",
                "The event you bought a ticket for got canceled. The screening might still continue. Your refund will be processed within 2-3 business days."
            );

            _messageAccess.Write(message);
        }

    }
}