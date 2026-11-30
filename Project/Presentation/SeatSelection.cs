public class SeatSelection
{
    const string Purple = "\u001b[38;2;250;0;221m";
    const string Normal = "\u001b[38;2;80;128;191m";
    const string Premium = "\u001b[38;2;240;153;80m";

    const string Deluxe = "\u001b[38;2;191;0;0m";
    const string Grey = "\u001b[90m";

    const string Reset = "\u001b[0m";

    const string Yellow = "\u001b[33m";


    private static SeatLogic _seatLogic = new();

    private int cursorX = 2;
    private int cursorY = 0;

    List<SeatModel> filledSeats = [];


    private List<SeatModel> toReserve = [];

    private readonly MovieRoom MovieRoom;
    private TimetableModel timeslot;

    private EventModel eventModel;

    private readonly int AmountToReserve;


    public SeatSelection(TimetableModel timetableModel, MovieRoom movieRoom, int amountToReserve, EventModel events)
    {
        MovieRoom = movieRoom;
        AmountToReserve = amountToReserve;
        timeslot = timetableModel;
        eventModel = events;
    }


    public List<SeatModel> Start()
    {

        // make a roomA
        // get the already reserved seats
        filledSeats = _seatLogic.SelectOrderedSeatsForViewing(timeslot);

        while (true)
        {
            Console.WriteLine("Please select the correct amount of seats.");
            Console.WriteLine("Navigate with arrows keys, press enter to select seat");
            Console.WriteLine("Press escape to quit your reservation.");
            Console.WriteLine("Press y to continue");

            Console.WriteLine(DrawAuditorium(filledSeats, toReserve));

            double totalPrice = toReserve.Sum(x => x.SeatCost);
            Console.WriteLine($"Room: {timeslot.RoomNumber}");
            Console.WriteLine($"Total price: {totalPrice:F2}");
            Console.WriteLine($"{toReserve.Count} / {AmountToReserve}");
            var keypress = Console.ReadKey().Key;

            // values to clamp the cursor in
            int rowOffset = MovieRoom.pattern[cursorY];
            int amountOfSeatsInRow = MovieRoom.seatArrangements[cursorY].Length;
            (int yMin, int yMax) = MovieRoom.yClamps[cursorX];

            SeatModel? model = getSeat();
            switch (keypress)
            {
                case ConsoleKey.RightArrow:
                    cursorX = Math.Clamp(cursorX + 1, rowOffset, rowOffset + amountOfSeatsInRow - 1);
                    break;
                case ConsoleKey.LeftArrow:
                    cursorX = Math.Clamp(cursorX - 1, rowOffset, amountOfSeatsInRow);
                    break;
                case ConsoleKey.UpArrow:
                    cursorY = Math.Clamp(cursorY - 1, yMin, yMax);
                    break;
                case ConsoleKey.DownArrow:
                    cursorY = Math.Clamp(cursorY + 1, yMin, yMax);
                    break;
                case ConsoleKey.Enter:
                    if (model is SeatModel model1 && CanAddChair(model1))
                    {
                        toReserve.Add(model1);
                    }

                    break;
                case ConsoleKey.Backspace:
                    if (model is SeatModel model2 && !filledSeats.Any(x => x.Id == model2.Id))
                    {
                        toReserve.Remove(model2);
                    }
                    break;
                case ConsoleKey.Y:
                    if (toReserve.Count == AmountToReserve)
                    {
                        Console.Clear();
                        bool confirmed = ConfirmationMenu(eventModel);
                        if (confirmed)
                        {
                            return toReserve;
                        }

                        Console.Clear();
                        continue;
                    }
                    break;
                case ConsoleKey.Escape:
                    return null;
            }


            Console.Clear();

        }
    }

    private bool CanAddChair(SeatModel seatModel)
    {
        bool isDisplayFresh = _seatLogic.IsSeatReserved(timeslot, seatModel) == filledSeats.Any(x => x.Id == seatModel.Id); 
        if (!isDisplayFresh)
        {
           filledSeats = _seatLogic.SelectOrderedSeatsForViewing(timeslot); 
        }

        return !_seatLogic.IsSeatReserved(timeslot, seatModel) &&
                        !toReserve.Any(x => x.Id == seatModel.Id) && toReserve.Count < AmountToReserve;
    }

    public bool ConfirmationMenu(EventModel eventModel)
    {
        List<OptionBase> options = new();
        ConsoleMenu menu = new();

        string confirmationMessage = "Are you sure you want to reserve the seats:\n";
        foreach (var item in toReserve)
        {
            var result = MovieRoom.GetSeatInfo(item);
            if (result != null)
            {
                (int row, int col) = ((int, int))result;
                switch (item.SeatType)
                {
                    case 1:
                        confirmationMessage += $"Normal Seat: Row {row}, Seat {col}, Price: €{item.SeatCost:F2} \n";
                        break;
                    case 2:
                        confirmationMessage += $"Premium Seat: Row {row}, Seat {col}, Price: €{item.SeatCost:F2}\n";
                        break;
                    case 3:
                        confirmationMessage += $"Deluxe Seat: Row {row}, Seat {col}, Price: €{item.SeatCost:F2}\n";
                        break;
                }
            }
        }
        if (eventModel != null)
            confirmationMessage += $"{toReserve.Count} x {eventModel.Name}, Price: €{eventModel.Cost * toReserve.Count:F2}\n";

        double totalPrice = toReserve.Sum(x => x.SeatCost);
        if (eventModel != null)
            totalPrice += toReserve.Count * eventModel.Cost;
        confirmationMessage += $"\nTotal Price: €{totalPrice:F2}\n";

        options.Add(new InfoOption(confirmationMessage));
        options.Add(new SelectOption("Continue"));
        menu.SetOptions(options);
        int userSelected = menu.SelectOption();
        return userSelected != -1;
    }



    public string DrawAuditorium(List<SeatModel> filledSeats, List<SeatModel> toReserve)
    {
        string finalResult = "";
        int rowNumber = 0;
        foreach (SeatModel[] row in MovieRoom.seatArrangements)
        {
            string mainSeat = "";
            string chair = "";

            int rowOffset = MovieRoom.pattern[rowNumber];


            for (int i = 0; i < rowOffset; i++) mainSeat += "     ";
            for (int i = 0; i < rowOffset; i++) chair += "     ";

            int seatNumber = 0;
            foreach (SeatModel seatModel in row)
            {
                if (seatNumber == cursorX - rowOffset && rowNumber == cursorY)
                {
                    mainSeat += $"  {Grey}█{Reset}  ";
                    chair += $"  {Grey}-{Reset}  ";

                }
                else
                    if (filledSeats.Any(x => x.Id == seatModel.Id))
                    {
                        mainSeat += $"  {Purple}█{Reset}  ";
                        chair += $"  {Purple}-{Reset}  ";

                    }
                    else if (toReserve.Any(x => x.Id == seatModel.Id))
                    {
                        mainSeat += $"  {Yellow}█{Reset}  ";
                        chair += $"  {Yellow}-{Reset}  ";
                    }
                    else
                    {
                        switch (seatModel.SeatType)
                        {
                            case 1:
                                mainSeat += $"  {Normal}█{Reset}  ";
                                chair += $"  {Normal}-{Reset}  ";
                                break;
                            case 2:
                                mainSeat += $"  {Premium}█{Reset}  ";
                                chair += $"  {Premium}-{Reset}  ";
                                break;
                            case 3:
                                mainSeat += $"  {Deluxe}█{Reset}  ";
                                chair += $"  {Deluxe}-{Reset}  ";
                                break;
                        }
                    }

                seatNumber++;
            }

            finalResult += mainSeat + "\n";
            finalResult += chair + "\n";

            rowNumber++;
        }

        // draw screen 

        string screen = "\n \n \n|";
        for (int i = 0; i < 14 * 4.25; i++)
        {
            screen += "-";
        }
        screen += "|";

        finalResult += screen;

        return finalResult;
    }

    private SeatModel? getSeat()
    {
        try
        {
            return MovieRoom.seatArrangements[cursorY][cursorX - MovieRoom.pattern[cursorY]];
        }
        catch (ArgumentOutOfRangeException)
        {
            return null;
        }
    }

}