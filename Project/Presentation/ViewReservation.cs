public class ViewReservation
{
    private readonly ReservationLogic _reservationLogic = new();
    private readonly TimetableLogic _timetableLogic = new();
    private readonly SeatOrderLogic _seatOrderLogic = new();
    private readonly SeatLogic _seatLogic = new();
    private readonly MovieLogic _movieLogic = new();

    private List<(ReservationModel, string, DateTime, double)> _reservations = [];
    private int _pageNumber = 0;
    private List<OptionBase> _options = new();

    public void Start()
    {
        FetchData(UserLogic.CurrentAccount);
        ScrollableMenu menu = new();
        _options.Clear();

        while (true)
        {

            int result = OldOrUpcoming();
            if (result == -1)
            {
                _options.Clear();
                return;
            }


            foreach (var item in _reservations)
            {
                (ReservationModel model, string title, DateTime time, double price) = item;

                // upcoming
                if ((time >= DateTime.Now && result == 1) || (time < DateTime.Now && result == 0))
                {
                    string infoline = $"{title}, {time}, {price}";
                    _options.Add(new ScrollOption(infoline));
                }

            }
            menu.SetOptions(_options);
            int option = menu.SelectOption();
            if (option == -1)
            {
                _options.Clear();
                continue;
            }
            ReservationModel selectedReservation = _reservations[option].Item1;
            System.Console.WriteLine(selectedReservation);
            if (selectedReservation is null) return;
            else
            {
                InspectReservation inspectReservation = new();
                inspectReservation.Start(selectedReservation);
                _options.Clear();
            }

        }
    }

    public int OldOrUpcoming()
    {
        ConsoleMenu menu = new();
        menu.SetOptions([new ScrollOption("Past"), new ScrollOption("Upcoming")]);

        return menu.SelectOption();
    }


    public void FetchData(UserModel user)
    {
        _reservations.Clear();
        List<ReservationModel> allReservations = _reservationLogic.GetByUser(user);
        foreach (ReservationModel reservation in allReservations)
        {
            // fetch movie
            TimetableModel timetable = _timetableLogic.Select((int)reservation.MovieShowingId);
            MovieModel movie = _movieLogic.Select((int)timetable.MovieId);

            _reservations.Add((reservation, movie.Title, timetable.HumanReadableStartTime, reservation.TotalCost));
        }
    }

    public void StartForAdmin(UserModel user)
    {
        FetchData(user);

        if (_reservations.Count == 0)
        {
            Console.Clear();
            Console.WriteLine("This user has no reservations.");
            Console.WriteLine("Press any key to return.");
            Console.ReadKey(true);
            return;
        }

        while (true)
        {
            ScrollableMenu menu = new();
            _options.Clear();

            foreach (var item in _reservations)
            {
                (ReservationModel model, string title, DateTime time, double price) = item;

                _options.Add(new ScrollOption(
                    $"#{model.Id} - {title} - {time:dd/MM/yyyy HH:mm} - {model.People} people - €{price:F2}"
                ));
            }

            menu.SetOptions(_options);

            int option = menu.SelectOption();

            if (option == -1)
            {
                return;
            }

            ReservationModel selectedReservation = _reservations[option].Item1;

            InspectReservation inspectReservation = new();
            inspectReservation.Start(selectedReservation);
        }
    }
}
