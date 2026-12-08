

public static class ParkingReservation
{


  public static void Start(TimetableModel timetable)
  {



    while (true)
    {
      List<OptionBase> _options = new();
      Console.Clear();
      long UserId = UserLogic.CurrentAccount.Id;

      _options.Add(new SelectOption("Yes"));
      _options.Add(new SelectOption("No"));



      ConsoleMenu Menu = new();
      Menu.SetOptions(_options);
      Console.Clear();
      Console.WriteLine("Do u want to reserve a parking spot");
      int chosenOption = Menu.SelectOption();
      if (chosenOption == -1) return;



      switch (_options[chosenOption].Label)
      {
        case "Yes":
          ReserveSpot(timetable);
          break;
        case "No":
          // laat hem door gaan zonder een parking spot te hebben
          break;
      }

    }
  }


  public static ParkingReservationModel ReserveSpot(TimetableModel timetable)
  {
    ParkingReservationLogic parkingReservationLogic = new();
    ReservationLogic reservationLogic = new();
    ParkingLogic parkingLogic = new();
    long parkingStartTime = timetable.StartTime - 30 * 60;
    long parkingEndTime = timetable.EndTime + 30 * 60;



    while (true)
    {
      // vraag aan de user voor een kenteken


      Console.WriteLine("enter ur licsense plate");
      string licsensePlate = Console.ReadLine();

      if (licsensePlate != null)
      {

        // hier display je de grid 
        // show grid and let them select what they want. 
        List<ParkingModel> parkingGrid = parkingLogic.SelectAll();
        DisplayGridFromList(parkingGrid);

        while (true)
        {
          Console.WriteLine("Which row?");
          string row = Console.ReadLine();
          Console.WriteLine("Which column?");
          string column = Console.ReadLine();
        }


      }
      else { Console.WriteLine("Please type something in."); }

    }








  }

  public static void LoopAndPrintAn2dArray(int[,] array)
  {

    // voeg een top layer van 
    string stringCount = "  ";

    for (int k = 0; k < array.GetLength(1); k++)
    {
      stringCount += $"{k}  ";
    }


    Console.WriteLine(stringCount);
    // row 
    for (int i = 0; i < array.GetLength(0); i++)
    {
      Console.Write($"{i}");

      for (int j = 0; j < array.GetLength(1); j++)
      {
        Console.Write(" []");
      }
      Console.WriteLine();
    }
  }



  public static void DisplayGridFromList(List<ParkingModel> spots)
  {
    
    foreach (ParkingModel spot in spots)
    {
      if (spot.GridRow == 0)
      {
        Console.Write($"{spot.GridColumn -4}");
      }
    }

    int currentRow = -1;

    foreach (ParkingModel spot in spots)
    {
      if (spot.GridRow != currentRow)
      {
        currentRow = spot.GridRow;
        Console.WriteLine();
        Console.Write($"Row {currentRow}: ");
      }
      Console.Write($"[{spot.GridColumn}] ");
    }
    Console.WriteLine();
  }
}







