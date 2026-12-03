public class Inbox
{
    private MessageLogic _messageLogic = new();
    private TimetableLogic _timetableLogic = new();
    private MovieLogic _movieLogic = new();
    private ReservationAccess _reservationAccess = new();
    private List<OptionBase> _options = new();
    private List<MessageModel> _messages = new();

    public void Start()
    {
        while (true)
        {
            Console.Clear();
            int chosenOption = Options();
            if (chosenOption == -1 || _messages.Count == 0)
            {
                break;
            }

            MessageModel selectedMessage = _messages[chosenOption];
            _messageLogic.MarkAsRead(selectedMessage.Id);
            ShowMessageDetails(selectedMessage);
        }
    }

    private int Options()
    {
        ConsoleMenu menu = new();
        _options.Clear();
        _messages = _messageLogic.GetMessagesForUser(UserLogic.CurrentAccount.Id);

        if (_messages.Count == 0)
        {
            _options.Add(new InfoOption("You have no messages."));
        }

        foreach (MessageModel message in _messages)
        {
            string prefix = message.IsRead ? "   " : "[!]";
            _options.Add(new SelectOption($"{prefix} {message.Title}"));
        }

        menu.SetOptions(_options);
        return menu.SelectOption();
    }

    private void ShowMessageDetails(MessageModel message)
    {
        Console.Clear();
        Console.WriteLine(message.Title);
        Console.WriteLine();
        Console.WriteLine(message.Description);
        Console.WriteLine();

        ReservationModel reservation = _reservationAccess.SelectAllById((int)message.ReservationId);
        if (reservation != null)
        {
            TimetableModel timetable = _timetableLogic.Select((int)reservation.MovieShowingId);
            MovieModel movie = _movieLogic.Select((int)timetable.MovieId);

            Console.WriteLine($"Movie: {movie.Title}");
            Console.WriteLine($"Date/Time: {timetable.HumanReadableStartTime:dd-MM-yyyy HH:mm}");
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to continue...");
        Console.ReadKey(true);
    }
}